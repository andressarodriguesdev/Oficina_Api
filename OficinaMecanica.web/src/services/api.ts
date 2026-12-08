import { encerrarSessao } from '../utils/session';
/**
 * HTTP client simples para integração com API .NET.
 *
 * Configure a URL base no arquivo .env:
 *   VITE_API_URL=https://localhost:5001/api
 *
 * Todas as rotas seguem o padrão REST:
 *   GET    /clientes
 *   GET    /clientes/{id}
 *   POST   /clientes
 *   PUT    /clientes/{id}
 *   DELETE /clientes/{id}
 *
 *   GET    /veiculos
 *   GET    /veiculos/{id}
 *   POST   /veiculos
 *   PUT    /veiculos/{id}
 *   DELETE /veiculos/{id}
 *
 *   GET    /ordens-servico
 *   GET    /ordens-servico/{id}
 *   POST   /ordens-servico
 *   PUT    /ordens-servico/{id}
 *   DELETE /ordens-servico/{id}
 *
 *   POST   /ordens-servico/{id}/enviar-aprovacao
 *   POST   /ordens-servico/{id}/aprovar
 *   POST   /ordens-servico/{id}/recusar
 *   POST   /ordens-servico/{id}/concluir
 *   POST   /ordens-servico/{id}/cancelar
 *   POST   /ordens-servico/{id}/reabrir
 *
 *   GET    /historico
 */

export const MSG_ACESSO_OS =
  'Você só pode acessar ordens de serviço atribuídas a você.';
export const MSG_REDE =
  'Não foi possível conectar ao servidor. Verifique sua conexão e tente novamente.';
export const MSG_SERVIDOR =
  'Ocorreu um erro no servidor. Tente novamente em instantes.';

const BASE_URL = (import.meta.env.VITE_API_URL as string) || '/api';

export class ApiError extends Error {
  status: number;

  constructor(message: string, status: number) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

/** Mensagem da API para o usuário; usa o texto padrão quando não há uma útil. */
export function mensagemDoErro(err: unknown, padrao: string): string {
  if (err instanceof ApiError && err.message && !/^Erro \d+$/.test(err.message)) {
    return err.message;
  }
  return padrao;
}

async function request<T>(
  path: string,
  options: RequestInit = {},
  responseType: 'json' | 'blob' = 'json',
): Promise<T> {
  const url = `${BASE_URL}${path}`;

  const headers: Record<string, string> = {
    'Content-Type': 'application/json',
    ...((options.headers as Record<string, string>) ?? {}),
  };

  // Recupera o JWT salvo após o login
  const token = localStorage.getItem('accessToken');

  // Envia o JWT nas requisições autenticadas
  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }

  let response: Response;

  try {
    response = await fetch(url, {
      ...options,
      headers,
    });
  } catch (cause) {
    // Falha de rede / servidor indisponível (status 0)
    console.error(cause);
    throw new ApiError(MSG_REDE, 0);
  }

  if (!response.ok) {
    let message = `Erro ${response.status}`;
    try {
      const body = await response.json();

      if (typeof body === 'string') {
        message = body;
      } else if (body?.errors && typeof body.errors === 'object') {
        // Erros de validação do ASP.NET: { errors: { Campo: ["mensagem"] } }
        const mensagens = Object.values(body.errors as Record<string, string[]>)
          .flat()
          .filter(Boolean);
        message = mensagens.length ? mensagens.join(' ') : message;
      } else {
        message =
          body.message ??
          body.mensagem ??
          body.title ??
          body.error ??
          message;
      }
    } catch {
      // Resposta não-JSON
    }

    // Sessão inválida ou expirada: volta ao login (exceto nas rotas de autenticação)
    if (
      response.status === 401 &&
      token &&
      !path.toLowerCase().startsWith('/auth/')
    ) {
      encerrarSessao();
    }

    // Resposta de erro sem corpo útil (ex.: proxy/gateway)
    if (response.status >= 500 && /^Erro \d+$/.test(message)) {
      message = MSG_SERVIDOR;
    }

    throw new ApiError(message, response.status);
  }

  // No Content
  if (response.status === 204) {
    return undefined as T;
  }

  // Arquivos/PDFs
  if (responseType === 'blob') {
    return response.blob() as Promise<T>;
  }

  return response.json() as Promise<T>;
}

export const api = {
  get: <T>(
    path: string,
    responseType: 'json' | 'blob' = 'json',
  ) =>
    request<T>(
      path,
      { method: 'GET' },
      responseType,
    ),

  post: <T>(
    path: string,
    body?: unknown,
  ) =>
    request<T>(path, {
      method: 'POST',
      body: body ? JSON.stringify(body) : undefined,
    }),

  put: <T>(
    path: string,
    body?: unknown,
  ) =>
    request<T>(path, {
      method: 'PUT',
      body: body ? JSON.stringify(body) : undefined,
    }),

  patch: <T>(
    path: string,
    body?: unknown,
  ) =>
    request<T>(path, {
      method: 'PATCH',
      body: body ? JSON.stringify(body) : undefined,
    }),

  delete: <T>(path: string) =>
    request<T>(path, {
      method: 'DELETE',
    }),
};

 export function getApiErrorMessage(
  error: unknown,
  fallback: string,
): string {
  if (error instanceof ApiError) {
    return error.message;
  }

  if (error instanceof Error && error.message) {
    return error.message;
  }

  return fallback;

};
