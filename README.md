# 🚗 Oficina Prime

<img width="1914" height="949" alt="image" src="https://github.com/user-attachments/assets/9e71ccc1-8d54-42e8-b9ad-181c9f733373" />
<img width="1908" height="948" alt="image" src="https://github.com/user-attachments/assets/662cb72b-bf66-471a-823d-1f8ce707a570" />

Sistema **Full Stack de gerenciamento para oficinas mecânicas**, desenvolvido para centralizar a operação da oficina em um único sistema.

🌐 **Online:** [app.oficinaprime.store](https://app.oficinaprime.store)

O **Oficina Prime** permite gerenciar clientes, veículos, mecânicos, peças, estoque, ordens de serviço, histórico de atendimentos, indicadores financeiros e produtividade.

O projeto evoluiu de uma aplicação de gerenciamento de Ordens de Serviço para uma solução mais completa de gestão da operação da oficina, contemplando também autenticação, perfis de acesso, cadastro da oficina, controle de estoque, auditoria e regras de negócio relacionadas ao ciclo de vida das OS.

---

## 📌 Sobre o projeto

O **Oficina Prime** tem como objetivo auxiliar oficinas mecânicas no gerenciamento de seus atendimentos e informações operacionais.

O sistema acompanha o ciclo completo de uma Ordem de Serviço, desde sua abertura até sua conclusão, incluindo aprovação, recusa, cancelamento e reabertura.

Além disso, mantém o histórico dos atendimentos, controla peças e estoque e disponibiliza indicadores para acompanhamento da operação.

### Módulos atuais

* 👤 Clientes
* 🚘 Veículos
* 👨‍🔧 Mecânicos
* 🔧 Ordens de Serviço
* 🔩 Peças e estoque
* 📦 Histórico de movimentação de estoque
* 🏢 Dados da oficina
* 📊 Dashboard
* 💰 Indicadores financeiros
* 📈 Indicadores de produtividade
* 📜 Histórico de atendimentos
* 🔐 Autenticação e recuperação de senha
* 👥 Perfis de acesso (Admin e Mecânico)
* 🕵️ Log de auditoria
* ✉️ Verificação de e-mail
* 📄 Geração de PDF
* 💬 Integração com WhatsApp

---

# 🚀 Funcionalidades

## 🔐 Autenticação e usuários

O sistema possui fluxo de cadastro e autenticação de usuários.

### Funcionalidades

* Cadastro de usuário
* Verificação de e-mail por código
* Login
* Logout
* Recuperação de senha por e-mail ("Esqueci minha senha")
* Bloqueio temporário após muitas tentativas de login
* Autenticação em dois fatores por código enviado por e-mail (disponível na API; desativada por padrão, tela de ativação ainda não implementada)
* Autenticação baseada em token (JWT)
* Validação de acesso às APIs protegidas
* Persistência do e-mail cadastrado durante o fluxo de verificação e retorno ao login

O fluxo de cadastro e acesso segue:

```text
Cadastro
   ↓
Envio do código de verificação
   ↓
Verificação do e-mail
   ↓
Retorno para o Login
   ↓
E-mail preenchido automaticamente
   ↓
Login (+ código por e-mail, se o 2FA estiver ativo)
   ↓
Acesso ao sistema
```

O envio de e-mails é realizado através do **Resend**, a partir do domínio próprio da aplicação.

---

## 👥 Perfis de acesso

O sistema possui dois perfis:

| Perfil       | Acesso                                                                                          |
|--------------|-------------------------------------------------------------------------------------------------|
| **Admin**    | Tudo: dados da oficina, financeiro, auditoria, cadastro de peças, gestão de mecânicos e usuários |
| **Mecânico** | Operação do dia a dia: clientes, veículos e Ordens de Serviço                                    |

### Regras

* O **primeiro usuário** cadastrado no sistema se torna **Admin**
* Os cadastros feitos pela tela de cadastro entram como **Mecânico**
* O Admin pode criar usuários para os mecânicos da oficina
* As permissões são validadas no backend (roles no token JWT), não apenas escondidas na interface

---

# 🏢 Oficina

O sistema possui cadastro e gerenciamento dos dados da oficina.

### Informações armazenadas

* Nome fantasia
* Razão social
* CNPJ
* Inscrição Estadual
* Telefone
* E-mail
* CEP
* Logradouro
* Número
* Complemento
* Bairro
* Cidade
* UF
* Endereço
* Logotipo

### Funcionalidades

* Cadastro da oficina
* Consulta dos dados cadastrados
* Edição dos dados da oficina (somente Admin)
* Persistência das informações no banco de dados

A estrutura foi preparada para permitir futuras integrações relacionadas à emissão de documentos fiscais e outros serviços.

---

# 👤 Clientes

O sistema permite gerenciar os clientes da oficina.

### Funcionalidades

* Cadastro de clientes
* Consulta de clientes cadastrados
* Visualização dos detalhes do cliente
* Associação de veículos ao cliente
* Histórico relacionado aos atendimentos
* Informações de contato
* Controle de clientes ativos e inativos

A tela de detalhes permite visualizar as informações do cliente e seus relacionamentos dentro do sistema.

---

# 🚘 Veículos

Os veículos são vinculados aos seus respectivos clientes e possuem histórico próprio de manutenção.

### Funcionalidades

* Cadastro de veículos
* Consulta de veículos
* Visualização dos detalhes do veículo
* Associação com cliente
* Marca
* Modelo
* Ano
* Placa
* Histórico de Ordens de Serviço
* Valor total investido em OS
* Data da última visita à oficina
* Quantidade de dias desde a última visita

Essas informações permitem acompanhar o histórico de manutenção de cada veículo e servem como base para futuras ações de relacionamento, como lembretes de revisão e retorno à oficina.

---

# 👨‍🔧 Mecânicos

O sistema permite acompanhar informações e indicadores relacionados aos mecânicos da oficina.

### Funcionalidades

* Cadastro de mecânicos (somente Admin)
* Criação de acesso ao sistema para o mecânico
* Visualização dos detalhes do mecânico
* Especialidade
* Telefone
* Ordens de Serviço relacionadas
* OS concluídas
* OS canceladas
* Valor de mão de obra em OS concluídas
* Indicadores de produtividade
* Controle de mecânicos ativos e inativos

Mecânicos inativos não podem ser atribuídos a novas Ordens de Serviço.

Além disso, um mecânico que possua vínculo com Ordens de Serviço não pode ser excluído fisicamente do sistema.

---

# 🔩 Peças e estoque

O módulo de peças permite controlar os materiais utilizados nas Ordens de Serviço.

### Informações da peça

* Nome
* Código
* Valor de custo
* Valor de venda
* Quantidade em estoque
* Estoque mínimo
* Situação ativa/inativa

### Funcionalidades

* Cadastro de peças (somente Admin)
* Consulta de peças
* Controle de quantidade em estoque
* Ajuste da quantidade final em estoque
* Controle de estoque mínimo e alerta de estoque baixo
* Ativação e inativação de peças
* Associação de peças às Ordens de Serviço
* Validação de disponibilidade de estoque
* Controle de reservas de estoque
* Histórico de movimentações de cada peça

Peças utilizadas em Ordens de Serviço não podem ser excluídas fisicamente. Nesses casos, a peça deve ser inativada.

---

## 📦 Controle de estoque

O sistema diferencia o **estoque físico** da quantidade disponível para novas Ordens de Serviço.

As peças utilizadas em Ordens de Serviço ativas podem ficar reservadas.

Os status que geram reserva de estoque são:

```text
Aberta
   ↓
Aguardando Aprovação
   ↓
Aprovada
   ↓
Reaberta
```

O sistema considera essas reservas para determinar a quantidade realmente disponível.

### Exemplo

```text
Estoque físico:       6
Reservado:            2
Disponível:           4
```

Nesse cenário, uma nova OS não poderá solicitar mais de 4 unidades daquela peça.

O backend é responsável pela validação definitiva do estoque.

---

## 📜 Histórico de movimentação de estoque

Toda alteração na quantidade de uma peça fica registrada, com quantidade anterior, quantidade posterior, motivo, usuário e data.

Tipos de movimentação:

* Saldo inicial (cadastro da peça)
* Ajuste manual
* Saída por Ordem de Serviço (ao concluir a OS)
* Estorno por reabertura de OS

---

# 🔧 Ordens de Serviço

A Ordem de Serviço é o principal fluxo operacional do sistema.

Cada OS pode estar relacionada a:

* Cliente
* Veículo
* Mecânico
* Serviços
* Peças e materiais
* Mão de obra
* Valores
* Histórico de alterações

---

# 🔄 Fluxo da Ordem de Serviço

O fluxo principal é:

```text
Aberta
   ↓
Aguardando Aprovação
   ↓
Aprovada
   ↓
Concluída
```

Também existem situações excepcionais.

### ❌ Recusada

```text
Aberta
   ↓
Aguardando Aprovação
   ↓
Recusada
   ↓
Fim do processo
```

Ao ser recusada, as reservas de estoque relacionadas à OS são liberadas.

### 🔄 Reaberta

Uma OS concluída pode ser reaberta quando necessário.

O motivo da reabertura deve ser informado.

```text
Concluída
   ↓
Reaberta
   ↓
Motivo obrigatório
   ↓
Novo atendimento
   ↓
Concluída
```

Quando uma OS concluída é reaberta, o sistema ajusta novamente o estoque e as reservas de acordo com as regras do processo.

### ❌ Cancelada

Uma OS pode ser cancelada conforme as regras do sistema.

O motivo do cancelamento é obrigatório.

```text
Aprovada
   ↓
Cancelada
   ↓
Motivo obrigatório
```

Ao cancelar a OS, as reservas correspondentes são liberadas.

---

# 📋 Detalhes da Ordem de Serviço

A tela de detalhes apresenta informações completas da OS.

### Identificação

* Número da OS
* Cliente
* Veículo
* Mecânico
* Status

### Serviços e peças

* Descrição do serviço
* Peças utilizadas
* Quantidade
* Valor unitário
* Valor total dos itens

### Valores

* Valor de mão de obra
* Valor total de peças
* Valor total dos itens
* Valor total da Ordem de Serviço

O **valor unitário das peças vem do cadastro da peça** (valor de venda) e não pode ser editado na OS. O backend ignora qualquer valor enviado pelo frontend; ao editar uma OS, o preço de um item já existente é mantido.

### Estoque

A tela também considera a disponibilidade da peça no estoque, respeitando as reservas existentes.

---

# 📦 Regras de estoque nas Ordens de Serviço

O sistema possui validações para impedir operações inconsistentes.

Entre elas:

* Não permitir quantidade maior que o estoque disponível
* Considerar reservas de outras OS
* Permitir o uso do estoque próprio da OS durante edição
* Impedir redução de estoque abaixo das quantidades reservadas
* Consumir fisicamente o estoque ao concluir a OS
* Liberar reservas ao cancelar ou recusar uma OS
* Recalcular reservas ao reabrir uma OS

Quando uma operação não pode ser realizada, o backend retorna um erro de regra de negócio tratado pela API.

O frontend apresenta a mensagem ao usuário sem interromper a aplicação.

---

# 🕐 Histórico da Ordem de Serviço

Cada Ordem de Serviço possui histórico de alterações.

A timeline permite acompanhar eventos importantes durante o ciclo da OS, incluindo alterações de status e ações que exigem justificativa.

---

# ⚙️ Ações da Ordem de Serviço

Dependendo do status, o sistema disponibiliza ações específicas, como:

* Editar OS
* Reabrir OS
* Cancelar OS
* Gerar PDF
* Enviar mensagem pelo WhatsApp
* Adicionar peças
* Atualizar itens
* Consultar disponibilidade de estoque

Ações que alteram o andamento da OS pedem confirmação em uma janela do próprio sistema.

Ordens de Serviço concluídas possuem regras específicas e não podem ser editadas livremente.

---

# 💰 Dashboard

O Dashboard apresenta uma visão geral da operação da oficina.

## 📊 Indicadores

Atualmente é possível acompanhar:

* Faturamento
* Quantidade de OS concluídas
* Quantidade de OS aguardando aprovação
* Quantidade de OS abertas
* Quantidade de clientes cadastrados
* Quantidade de veículos cadastrados
* Quantidade total de Ordens de Serviço

---

## 🕐 Ordens de Serviço recentes

O Dashboard apresenta as Ordens de Serviço mais recentes.

É possível filtrar os resultados por:

* Hoje
* Últimos 7 dias
* Últimos 30 dias
* Todas as OS

Ao selecionar uma OS, o sistema direciona para sua respectiva tela de detalhes.

---

# 📈 Indicadores financeiros e produtividade

O sistema possui uma visão dos resultados operacionais da oficina (somente Admin).

Entre os indicadores estão:

* Faturamento
* Valores de mão de obra
* Valores de peças
* Valores das Ordens de Serviço
* OS concluídas
* OS canceladas
* Produtividade por mecânico

As informações são calculadas a partir dos dados operacionais registrados no sistema.

---

# 🕵️ Auditoria

As ações importantes ficam registradas em um log de auditoria, consultado apenas pelo Admin.

Cada registro guarda:

* Usuário que realizou a ação
* Ação realizada
* Entidade afetada (OS, peça, mecânico etc.)
* Descrição
* Data e hora

---

# 📄 Geração de PDF

O sistema possui geração de Ordem de Serviço em PDF utilizando **QuestPDF**.

O documento pode apresentar:

* Dados da oficina
* Informações do cliente
* Dados do veículo
* Descrição técnica do serviço
* Lista de peças utilizadas
* Valores de mão de obra
* Resumo financeiro
* Espaço para assinaturas

O PDF funciona como documento de registro da Ordem de Serviço.

---

# 💬 WhatsApp

O sistema possui integração para envio de mensagens relacionadas à Ordem de Serviço através do WhatsApp.

A funcionalidade também serve como base para futuras ações de relacionamento com clientes, como:

* Avisos sobre andamento da OS
* Comunicação de conclusão
* Lembretes de retorno
* Revisões preventivas

---

# 🧭 Navegação

O sistema possui navegação entre listagens, cadastros e telas de detalhes.

Principais fluxos:

```text
Dashboard
   ↓
Ordens de Serviço
   ↓
Detalhes da OS
```

```text
Clientes
   ↓
Detalhes do Cliente
   ↓
Veículos relacionados
```

```text
Veículos
   ↓
Detalhes do Veículo
   ↓
Histórico de OS
```

```text
Mecânicos
   ↓
Detalhes do Mecânico
   ↓
Indicadores e OS relacionadas
```

```text
Peças
   ↓
Estoque e histórico de movimentações
   ↓
Ordens de Serviço
```

```text
Configurações
   ↓
Dados da oficina
```

---

# 🏗️ Arquitetura

O projeto possui frontend separado do backend e utiliza uma arquitetura em camadas no backend.

```text
OficinaMecanica
│
├── OficinaMecanica.Api
│   ├── Controllers
│   ├── Configurations
│   └── Dockerfile
│
├── OficinaMecanica.Application
│   ├── Services
│   ├── DTOs
│   └── Exceptions
│
├── OficinaMecanica.Domain
│   └── Entities
│
├── OficinaMecanica.Infrastructure
│   ├── Data (DbContext e Migrations)
│   ├── Repositories
│   └── Services (PDF, e-mail)
│
├── OficinaMecanica.Tests          → testes de API e de regras (xUnit)
│
├── OficinaMecanica.web            → frontend React
│   ├── pages
│   ├── components
│   └── services
│
├── scripts
│   └── dados-exemplo.sql          → dados fictícios para demonstração
│
├── render.yaml                    → infraestrutura do deploy (Render)
└── DEPLOY.md                      → passo a passo do deploy
```

A separação por camadas busca manter as responsabilidades do sistema organizadas entre domínio, regras de negócio, infraestrutura e exposição da API.

---

# 🗄️ Principais entidades

A estrutura atual do domínio possui entidades relacionadas à operação da oficina.

```text
Usuário (Admin / Mecânico)
│
Oficina
│
├── Cliente
│   │
│   └── Veículo
│
├── Mecânico
│
├── Peças
│   │
│   └── Movimentações de estoque
│
├── Ordem de Serviço
│      │
│      ├── Itens
│      │   └── Peças
│      │
│      └── Histórico
│
└── Log de auditoria
```

A Ordem de Serviço centraliza o relacionamento entre cliente, veículo, mecânico, serviços, peças, valores e histórico.

---

# 🛡️ Tratamento de regras de negócio

As regras críticas são validadas no backend.

Quando uma operação não pode ser realizada, a API retorna uma resposta adequada para que o frontend apresente a mensagem ao usuário.

Exemplo:

```text
Frontend
   ↓
Solicitação
   ↓
API
   ↓
Validação da regra de negócio
   ↓
409 Conflict / 400 Bad Request
   ↓
Mensagem apresentada na interface
```

Esse comportamento evita que uma exceção de regra de negócio interrompa o processo de execução da API durante uma operação normal do sistema.

---

# 💻 Tecnologias utilizadas

## Back-end

* C#
* .NET 10
* ASP.NET Core Web API
* Entity Framework Core
* PostgreSQL
* Npgsql
* QuestPDF
* Swagger
* JWT
* Resend
* xUnit

## Front-end

* React
* TypeScript
* Vite
* React Router
* Tailwind CSS
* Lucide Icons
* Vitest + Testing Library

## Infraestrutura

* Docker
* Render (API, site e banco)
* Domínio próprio com HTTPS

---

# 🔐 Segurança e autenticação

O sistema possui autenticação para proteger as operações da API.

* As APIs que exigem usuário autenticado utilizam autorização baseada em token (JWT)
* As permissões por perfil (Admin / Mecânico) são validadas no backend
* Senhas armazenadas com hash
* Bloqueio temporário após várias tentativas de login sem sucesso
* CORS liberado apenas para os endereços do site
* Ações importantes registradas no log de auditoria

As credenciais e chaves de serviços externos **não fazem parte do código-fonte**: são configuradas por variáveis de ambiente (produção) ou User Secrets (desenvolvimento).

---

# 🧪 Testes

O projeto possui testes automatizados no backend e no frontend.

| Projeto  | Ferramenta                | Testes |
|----------|---------------------------|--------|
| Backend  | xUnit + WebApplicationFactory (banco em memória) | 73 |
| Frontend | Vitest + Testing Library  | 21     |

Os testes cobrem, entre outros:

* Cadastro de usuário e regra do primeiro Admin
* Login com código em dois fatores
* Controle de acesso por perfil nas Ordens de Serviço
* Regras de status e estoque das Ordens de Serviço
* Preço das peças vindo do cadastro
* Filtros e permissões nas telas de OS
* Janela de confirmação

Para rodar:

```bash
# backend (na raiz da solução)
dotnet test

# frontend
cd OficinaMecanica.web
npm test
```

Além dos testes automatizados, os principais fluxos (cadastro, OS, estoque, PDF, dashboard) foram validados manualmente.

---

# ▶️ Como rodar localmente

### Pré-requisitos

* .NET SDK 10
* Node.js 22
* PostgreSQL

### Back-end

Configure a conexão com o banco e a chave do JWT por User Secrets (não coloque segredos no `appsettings.json`):

```bash
cd OficinaMecanica.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=oficina;Username=postgres;Password=SUA_SENHA"
dotnet user-secrets set "Jwt:Key" "UMA_CHAVE_LONGA_E_ALEATORIA"
dotnet user-secrets set "Resend:ApiToken" "SUA_CHAVE_DO_RESEND"
dotnet user-secrets set "Database:MigrarAoIniciar" "true"
dotnet run --launch-profile https
```

Com `Database:MigrarAoIniciar` ativo, as tabelas são criadas ao iniciar a API.
O Swagger fica disponível em `https://localhost:7201/swagger`.

### Front-end

```bash
cd OficinaMecanica.web
npm install
npm run dev
```

Em desenvolvimento, o Vite repassa as chamadas `/api` para a API local (`https://localhost:7201`).

### Dados de exemplo (opcional)

Depois de cadastrar a oficina no sistema, rode o script `scripts/dados-exemplo.sql` no banco (por exemplo, no Query Tool do pgAdmin). Ele cria mecânicos, clientes, veículos e peças fictícios e pode ser executado mais de uma vez sem duplicar dados.

---

# 🛣️ Roadmap

## ✅ Implementado

* [x] Gestão de clientes
* [x] Detalhes do cliente
* [x] Gestão de veículos
* [x] Detalhes do veículo
* [x] Histórico de veículos
* [x] Gestão de mecânicos
* [x] Detalhes do mecânico
* [x] Gestão de peças
* [x] Controle de estoque
* [x] Reserva de estoque
* [x] Ajuste de estoque
* [x] Histórico de movimentação de estoque
* [x] Ordens de Serviço
* [x] Fluxo de aprovação
* [x] Controle de status da OS
* [x] Histórico e timeline da OS
* [x] Reabertura de OS
* [x] Cancelamento de OS
* [x] Recusa de OS
* [x] Validação de estoque
* [x] Cálculo de valores
* [x] Preço das peças fixado pelo cadastro
* [x] Dashboard
* [x] Filtros de período
* [x] Indicadores financeiros
* [x] Indicadores de produtividade
* [x] Geração de PDF
* [x] Integração com WhatsApp
* [x] Autenticação
* [x] Cadastro de usuário
* [x] Verificação de e-mail
* [x] Recuperação de senha
* [x] Perfis de usuário (Admin e Mecânico)
* [x] Usuário administrador
* [x] Controle de acesso e permissões
* [x] Log de auditoria
* [x] Cadastro da oficina
* [x] Edição dos dados da oficina
* [x] Tratamento de erros de regras de negócio
* [x] Navegação entre listagens e detalhes
* [x] Testes automatizados (backend e frontend)
* [x] Deploy da aplicação (Render + domínio próprio)

## 🚧 Em refinamento

* [ ] Refinamento visual das telas
* [ ] Refinamento dos históricos
* [ ] Evolução da experiência do usuário
* [ ] Revisão geral das regras de negócio
* [ ] Tela para ativar a autenticação em dois fatores
* [ ] Ampliação dos testes de regressão

## 🔮 Próximas evoluções

* [ ] Aprovação de OS pelo cliente
* [ ] Automação de mensagens de retorno e revisão
* [ ] Controle financeiro avançado
* [ ] Agenda da oficina
* [ ] Relatórios
* [ ] Integrações fiscais
* [ ] Evolução da gestão de estoque

---

# 🚀 Deploy

A aplicação está publicada no **Render**, com toda a infraestrutura descrita no arquivo `render.yaml`:

| Recurso | Serviço                                      |
|---------|----------------------------------------------|
| Banco   | PostgreSQL gerenciado                        |
| API     | .NET 10 em container Docker                  |
| Site    | Frontend React estático, em domínio próprio com HTTPS |

* Cada push na branch `main` publica a API e o site novamente
* As migrations são aplicadas automaticamente quando a API inicia
* Segredos (conexão, chave do JWT, chave do Resend) ficam apenas nas variáveis de ambiente do Render

O passo a passo completo está em [DEPLOY.md](DEPLOY.md).

## Estratégia para múltiplos ambientes

O mesmo código-fonte pode ser implantado em diferentes ambientes, separando as configurações por variáveis de ambiente.

```text
                    Mesmo código
                         │
          ┌──────────────┼──────────────┐
          ↓              ↓              ↓
      Portfólio       Cliente A      Cliente B
          │              │              │
       Banco A         Banco B         Banco C
```

Cada implantação possui suas próprias configurações, incluindo:

* Banco de dados
* Chaves de autenticação
* Chaves de serviços externos
* Configurações da aplicação

A estratégia permite manter o código centralizado enquanto os ambientes permanecem isolados.

---

# 📚 Documentação

* [DEPLOY.md](DEPLOY.md) — como publicar a aplicação no Render
* [scripts/dados-exemplo.sql](scripts/dados-exemplo.sql) — dados fictícios para demonstração
* Guia do usuário — tutorial de uso do sistema
* Swagger — documentação interativa da API (em desenvolvimento, em `/swagger`)

Próximos documentos planejados:

* Requisitos funcionais e regras de negócio
* Modelo de domínio e banco de dados
* Documentação das telas

---

# 📌 Status do projeto

✅ **MVP publicado**

O **Oficina Prime** está online em [app.oficinaprime.store](https://app.oficinaprime.store), com módulos de clientes, veículos, mecânicos, peças, estoque e Ordens de Serviço, além de autenticação, perfis de acesso, cadastro da oficina, dashboard, indicadores, auditoria, histórico operacional, geração de documentos e integração com WhatsApp.

A aplicação segue em **evolução**, com refinamentos de experiência do usuário e novas funcionalidades.

---

# 👩‍💻 Desenvolvido por

**Andressa Rodrigues**

Desenvolvedora Full Stack

### Tecnologias principais

* C#
* .NET
* React
* TypeScript
* PostgreSQL
* Entity Framework Core

---

# 📸 Demonstração

As telas principais aparecem no início deste README. Para ver o sistema funcionando, acesse [app.oficinaprime.store](https://app.oficinaprime.store).

---

# 📄 Licença

Este projeto possui finalidade de **estudo, portfólio e demonstração técnica**.
