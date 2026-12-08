import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";

import { ToastProvider } from "./components/ui/Toast";

import { AppLayout } from "./components/layout/AppLayout";

import { RotaAdmin } from "./components/layout/RotaAdmin";

import { Login } from "./pages/Login";

import { Dashboard } from "./pages/Dashboard";

import { Clientes } from "./pages/Clientes";

import { ClienteDetalhes } from "./pages/ClienteDetalhes";

import { Veiculos } from "./pages/Veiculos";

import { VeiculoDetalhes } from "./pages/VeiculoDetalhes";

import { OrdensServico } from "./pages/OrdensServico";

import { OrdemDetalhes } from "./pages/OrdemDetalhes";

import { OrdemEditar } from "./pages/OrdemEditar";

import { Financeiro } from "./pages/Financeiro";

import { Mecanicos } from "./pages/MecanicosPage";

import { MecanicoDetalhes } from "./pages/MecanicoDetalhes";

import { CriarOficina } from "./pages/CriarOficina";

import { EditarOficina } from "./pages/EditarOficina";

import { Cadastro } from "./pages/Cadastro";

import { ThemeProvider } from "./context/ThemeContext";

import { VerificarEmail } from "./pages/VerificarEmail";

import { EsqueciSenha } from "./pages/EsqueciSenha";

import { Pecas } from "./pages/Pecas";

import { temSessao } from "./utils/session";

/**
 * Endereço raiz e endereços desconhecidos: quem já está logado vai para o
 * Dashboard; quem não está, para o login. É um componente (e não um
 * <Navigate> fixo) para conferir a sessão a cada navegação.
 */
function RotaInicial() {
  return <Navigate to={temSessao() ? "/painel" : "/login"} replace />;
}

function App() {
  return (
    <ThemeProvider>
      <ToastProvider>
        <BrowserRouter>
          <Routes>
            <Route
              path="/"
              element={<RotaInicial />}
            />

            <Route
              path="/login"
              element={<Login />}
            />

            <Route
              path="/cadastro"
              element={<Cadastro />}
            />

            <Route
              path="/verificar-email"
              element={<VerificarEmail />}
            />

            <Route
              path="/esqueci-senha"
              element={<EsqueciSenha />}
            />

            <Route
              path="/criar-oficina"
              element={<CriarOficina />}
            />

            <Route element={<AppLayout />}>
              <Route
                path="/painel"
                element={<Dashboard />}
              />

              <Route
                path="/clientes"
                element={<Clientes />}
              />

              <Route
                path="/clientes/:id"
                element={<ClienteDetalhes />}
              />

              <Route
                path="/veiculos"
                element={<Veiculos />}
              />

              <Route
                path="/veiculos/:id"
                element={<VeiculoDetalhes />}
              />

              <Route
                path="/pecas"
                element={<Pecas />}
              />

              <Route
                path="/ordens-servico"
                element={<OrdensServico />}
              />

              <Route
                path="/ordens-servico/:id"
                element={<OrdemDetalhes />}
              />

              <Route
                path="/ordens-servico/:id/editar"
                element={<OrdemEditar />}
              />

              <Route
                path="/configuracoes"
                // A antiga tela de Configurações não gravava nada: o endereço
                // segue valendo e leva aos dados reais da oficina
                element={<Navigate to="/configuracoes/oficina" replace />}
              />

              <Route
                path="/configuracoes/oficina"
                element={<RotaAdmin><EditarOficina /></RotaAdmin>}
              />

              <Route
                path="/financeiro"
                element={<RotaAdmin><Financeiro /></RotaAdmin>}
              />

              <Route
                path="/mecanicos"
                element={<Mecanicos />}
              />

              <Route
                path="/mecanicos/:id"
                element={<MecanicoDetalhes />}
              />

              <Route
                path="*"
                element={<RotaInicial />}
              />
            </Route>
          </Routes>
        </BrowserRouter>
      </ToastProvider>
    </ThemeProvider>
  );
}

export default App;