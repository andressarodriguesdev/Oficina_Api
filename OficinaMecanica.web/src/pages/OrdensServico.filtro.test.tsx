import { cleanup, render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';

import { ToastProvider } from '../components/ui/Toast';
import { OrdensServico } from './OrdensServico';

// vi.mock é içado para o topo do arquivo: os dados precisam vir de vi.hoisted
const { osBase } = vi.hoisted(() => ({
  osBase: {
    clienteId: 'c1',
    veiculoId: 'v1',
    mecanicoId: 'm1',
    valorMaoObra: 100,
    valorTotal: 100,
    dataCriacao: '2026-12-01T10:00:00Z',
  },
}));

vi.mock('../services/ordens', async (importOriginal) => {
  const original = await importOriginal<typeof import('../services/ordens')>();

  return {
    ...original,
    listOrdens: vi.fn().mockResolvedValue([
      { ...osBase, id: 'aaaaaaaa-0000-0000-0000-000000000000', descricao: 'Troca de oleo', status: 0 },
      { ...osBase, id: 'bbbbbbbb-0000-0000-0000-000000000000', descricao: 'Revisao', status: 4 },
      { ...osBase, id: 'cccccccc-0000-0000-0000-000000000000', descricao: 'Freios', status: 0 },
    ]),
  };
});

vi.mock('../services/clientes', () => ({ listClientes: vi.fn().mockResolvedValue([]) }));
vi.mock('../services/veiculos', () => ({ listVeiculos: vi.fn().mockResolvedValue([]) }));
vi.mock('../services/mecanico', () => ({ listMecanico: vi.fn().mockResolvedValue([]) }));

afterEach(cleanup);

function renderLista(url: string) {
  return render(
    <ToastProvider>
      <MemoryRouter initialEntries={[url]}>
        <Routes>
          <Route path="/ordens-servico" element={<OrdensServico />} />
        </Routes>
      </MemoryRouter>
    </ToastProvider>,
  );
}

describe('OrdensServico - filtro de status pela URL (links do Dashboard)', () => {
  it('?status=0 abre só as OS abertas, com o filtro já selecionado', async () => {
    renderLista('/ordens-servico?status=0');

    expect((await screen.findAllByText('#AAAAAAAA')).length).toBeGreaterThan(0);
    expect(screen.getAllByText('#CCCCCCCC').length).toBeGreaterThan(0);
    expect(screen.queryAllByText('#BBBBBBBB')).toHaveLength(0);

    const filtro = screen.getByDisplayValue('Aberta') as HTMLSelectElement;
    expect(filtro.value).toBe('0');
  });

  it('sem filtro na URL mostra todas as OS', async () => {
    renderLista('/ordens-servico');

    expect((await screen.findAllByText('#AAAAAAAA')).length).toBeGreaterThan(0);
    expect(screen.getAllByText('#BBBBBBBB').length).toBeGreaterThan(0);
    expect(screen.getAllByText('#CCCCCCCC').length).toBeGreaterThan(0);
  });

  it('status inválido na URL é ignorado (mostra todas)', async () => {
    renderLista('/ordens-servico?status=99');

    expect((await screen.findAllByText('#BBBBBBBB')).length).toBeGreaterThan(0);
    expect(screen.getAllByText('#AAAAAAAA').length).toBeGreaterThan(0);
  });
});
