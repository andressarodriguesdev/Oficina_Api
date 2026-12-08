# Deploy no Render

O arquivo `render.yaml` cria tudo de uma vez:

| Recurso       | Nome no Render | O que é                                   |
|---------------|----------------|-------------------------------------------|
| Banco         | `oficina-db`   | Postgres                                  |
| API           | `oficina-api`  | .NET 10 em Docker (`OficinaMecanica.Api/Dockerfile`) |
| Site          | `oficina-web`  | Front React (arquivos estáticos)          |

As tabelas são criadas sozinhas quando a API inicia (`Database__MigrarAoIniciar=true`).
A chave do JWT é gerada pelo Render. Nenhum segredo fica no Git.

## 1. Antes: e-mail (Resend)

O cadastro e o código de login (2FA) são enviados por e-mail, de
`seguranca@oficinaprime.store`. **Sem isso ninguém consegue entrar.**

1. No [Resend](https://resend.com), em **Domains**, adicione `oficinaprime.store`
   e cadastre no seu provedor de domínio os registros DNS que ele mostrar.
   Espere o status ficar **Verified**.
2. Em **API Keys**, crie uma chave com permissão de envio e guarde-a para o passo 2.

## 2. Criar no Render

1. Acesse o [Render](https://dashboard.render.com) e entre com a conta do GitHub.
2. **New → Blueprint** → escolha o repositório `Oficina_Api`, branch `main`.
3. O Render vai pedir três valores:

   | Variável                  | Valor                                         |
   |---------------------------|-----------------------------------------------|
   | `Resend__ApiToken`        | a chave criada no Resend                      |
   | `Cors__AllowedOrigins__0` | `https://oficina-web.onrender.com`            |
   | `VITE_API_URL`            | `https://oficina-api.onrender.com/api`        |

   Os endereços acima valem se esses nomes estiverem livres no Render.
   Se não estiverem, ele acrescenta um final (ex.: `oficina-api-x1y2`); nesse caso
   corrija no passo 3.
4. Clique em **Apply** e aguarde. A API (Docker) leva alguns minutos no primeiro build.

## 3. Conferir os endereços

1. No painel, abra `oficina-api` e copie a URL do topo. Abra `<URL>/health`:
   deve aparecer `{"status":"ok"}`.
2. Abra `oficina-web` e copie a URL dele.
3. Se alguma URL for diferente da que você digitou no passo 2:
   - `oficina-api` → **Environment** → `Cors__AllowedOrigins__0` = URL do site,
     **sem barra no final**. Salve (a API reinicia sozinha).
   - `oficina-web` → **Environment** → `VITE_API_URL` = URL da API + `/api`.
     Salve e faça **Manual Deploy → Deploy latest commit**: esse valor entra
     no build do site, então precisa gerar de novo.

## 4. Primeiro acesso

Abra o site e **cadastre a sua conta antes de divulgar o endereço**: o primeiro
usuário do sistema vira Admin. Os próximos cadastros entram como mecânicos.

## Atualizações

Cada push na `main` faz o Render publicar a API e o site de novo. Migrations novas
são aplicadas sozinhas quando a API inicia.

## Limites do plano gratuito

- A API **dorme após 15 minutos sem acesso**; o primeiro acesso depois disso
  demora cerca de 1 minuto.
- O **Postgres gratuito expira** (cerca de 30 dias após criado) e os dados são
  apagados depois. Para uso real, mude o banco para um plano pago antes disso,
  no painel do `oficina-db`.

## Problemas comuns

| Sintoma                                   | Causa provável                                     |
|-------------------------------------------|----------------------------------------------------|
| Site abre, mas login/cadastro dá erro de rede | `VITE_API_URL` errado ou `Cors__AllowedOrigins__0` diferente da URL do site |
| "Não foi possível enviar o código"        | Domínio não verificado no Resend ou `Resend__ApiToken` errado |
| `/health` retorna 503                     | API sem acesso ao banco (veja os **Logs** da `oficina-api`) |
| Atualizar a página dá 404                 | Regra de rewrite do site ausente (está no `render.yaml`) |
