import { useCallback, useRef, useState } from 'react';

import { ConfirmDialog } from './ConfirmDialog';

interface OpcoesConfirmacao {
  titulo: string;
  mensagem: string;
  /** Texto do botão de confirmar (padrão: "Confirmar"). */
  rotuloConfirmar?: string;
}

/**
 * Substitui o window.confirm pela janela de confirmação do sistema
 * (mesmo visual nos dois temas). Uso:
 *
 *   const { confirmar, dialogoConfirmacao } = useConfirmacao();
 *   if (!(await confirmar({ titulo: 'Remover item', mensagem: '...' }))) return;
 *   ...
 *   return <>{...}{dialogoConfirmacao}</>;
 */
export function useConfirmacao() {
  const [opcoes, setOpcoes] = useState<OpcoesConfirmacao | null>(null);
  const responder = useRef<((confirmou: boolean) => void) | null>(null);

  const confirmar = useCallback(
    (novas: OpcoesConfirmacao) =>
      new Promise<boolean>((resolve) => {
        // Uma confirmação pendente anterior conta como cancelada
        responder.current?.(false);
        responder.current = resolve;
        setOpcoes(novas);
      }),
    [],
  );

  const finalizar = (confirmou: boolean) => {
    responder.current?.(confirmou);
    responder.current = null;
    setOpcoes(null);
  };

  const dialogoConfirmacao = (
    <ConfirmDialog
      open={opcoes !== null}
      title={opcoes?.titulo ?? ''}
      message={opcoes?.mensagem ?? ''}
      confirmLabel={opcoes?.rotuloConfirmar ?? 'Confirmar'}
      onConfirm={() => finalizar(true)}
      onClose={() => finalizar(false)}
    />
  );

  return { confirmar, dialogoConfirmacao };
}
