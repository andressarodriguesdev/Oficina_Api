import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react';
import { afterEach, describe, expect, it, vi } from 'vitest';

import { useConfirmacao } from './useConfirmacao';

function Exemplo({ aoResponder }: { aoResponder: (ok: boolean) => void }) {
  const { confirmar, dialogoConfirmacao } = useConfirmacao();

  return (
    // Dentro de um form de propósito: os botões da janela não podem enviá-lo
    <form data-testid="form">
      <button
        type="button"
        onClick={async () =>
          aoResponder(
            await confirmar({
              titulo: 'Remover item',
              mensagem: 'Remover o item "Filtro"?',
              rotuloConfirmar: 'Remover',
            }),
          )
        }
      >
        Abrir
      </button>
      {dialogoConfirmacao}
    </form>
  );
}

describe('useConfirmacao', () => {
  afterEach(cleanup);

  it('resolve true ao confirmar, sem enviar o formulário', async () => {
    const aoResponder = vi.fn();
    const enviar = vi.fn((e: Event) => e.preventDefault());
    render(<Exemplo aoResponder={aoResponder} />);
    screen.getByTestId('form').addEventListener('submit', enviar);

    fireEvent.click(screen.getByText('Abrir'));
    expect(await screen.findByText('Remover o item "Filtro"?')).toBeTruthy();

    fireEvent.click(screen.getByRole('button', { name: 'Remover' }));

    await waitFor(() => expect(aoResponder).toHaveBeenCalledWith(true));
    expect(enviar).not.toHaveBeenCalled();
    await waitFor(() =>
      expect(screen.queryByText('Remover o item "Filtro"?')).toBeNull(),
    );
  });

  it('resolve false ao cancelar', async () => {
    const aoResponder = vi.fn();
    render(<Exemplo aoResponder={aoResponder} />);

    fireEvent.click(screen.getByText('Abrir'));
    fireEvent.click(await screen.findByRole('button', { name: 'Cancelar' }));

    await waitFor(() => expect(aoResponder).toHaveBeenCalledWith(false));
    expect(aoResponder).toHaveBeenCalledTimes(1);
  });
});
