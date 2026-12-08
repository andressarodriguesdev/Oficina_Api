import { useState } from 'react';
import { Navigate, Outlet, useLocation } from 'react-router-dom';

import { temSessao } from '../../utils/session';
import { Sidebar } from './Sidebar';
import { Topbar } from './Topbar';

const titles: Record<string, { title: string; subtitle: string }> = {

  '/': {
    title: 'Dashboard',
    subtitle: 'Visão geral da oficina',
  },

  '/painel': {
    title: 'Dashboard',
    subtitle: 'Visão geral da oficina',
  },

  '/clientes': {
    title: 'Clientes',
    subtitle: 'Gerencie os clientes da oficina',
  },

  '/veiculos': {
    title: 'Veículos',
    subtitle: 'Gerencie os veículos cadastrados',
  },

  '/ordens-servico': {
    title: 'Ordens de Serviço',
    subtitle: 'Controle completo das OS',
  },

  '/mecanicos': {
    title: 'Mecânicos',
    subtitle: 'Gerencie os mecânicos da oficina',
  },

  '/pecas': {
  title: 'Peças',
  subtitle: 'Gerencie as peças e o estoque da oficina',
},


  '/configuracoes/oficina': {
    title: 'Dados da oficina',
    subtitle: 'Informações cadastrais da oficina',
  },

  '/financeiro': {
    title: 'Faturamento',
    subtitle: 'Acompanhe seu faturamento',
  },

};

export function AppLayout() {

  const [sidebarOpen, setSidebarOpen] = useState(false);

  const location = useLocation();

  const matchKey =
    Object.keys(titles)
      .sort((a, b) => b.length - a.length)
      .find(
        (key) =>
          location.pathname === key ||
          location.pathname.startsWith(`${key}/`)
      ) ?? '/';

  const { title, subtitle } =
    titles[matchKey] ?? titles['/'];

  // Sem login, nenhuma tela interna chega a aparecer
  if (!temSessao()) {
    return <Navigate to="/login" replace />;
  }

  return (

    <div className="flex h-screen overflow-hidden bg-[var(--app-bg)]">

      <Sidebar
        open={sidebarOpen}
        onClose={() => setSidebarOpen(false)}
      />

      <div className="flex min-w-0 flex-1 flex-col">

        <Topbar
          title={title}
          subtitle={subtitle}
          onMenuClick={() => setSidebarOpen(true)}
          // Em qualquer tela que não seja o próprio Dashboard
          mostrarVoltarPainel={location.pathname !== '/painel'}
        />

        <main className="flex-1 overflow-y-auto px-5 py-6 lg:px-8">

          <div className="mx-auto max-w-7xl">

            <Outlet />

          </div>

        </main>

      </div>

    </div>

  );
}