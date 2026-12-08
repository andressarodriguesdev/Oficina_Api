-- =====================================================================
-- Dados de exemplo: mecânicos, clientes, veículos e peças
--
-- Como usar (pgAdmin): abra o banco, Tools > Query Tool, cole tudo e
-- execute (F5). Pré-requisito: a oficina já cadastrada no sistema
-- (tela "Dados da oficina").
--
-- Seguro para rodar mais de uma vez: se os dados de exemplo já existirem
-- (peça de código EX-001), o script não insere nada de novo.
-- Nomes, telefones, e-mails e placas são fictícios.
-- =====================================================================

DO $$
DECLARE
    v_oficina   uuid;
    v_qtd       int;
    -- clientes
    c_ana       uuid := gen_random_uuid();
    c_bruno     uuid := gen_random_uuid();
    c_carla     uuid := gen_random_uuid();
    c_diego     uuid := gen_random_uuid();
    c_elaine    uuid := gen_random_uuid();
    c_fabio     uuid := gen_random_uuid();
BEGIN
    SELECT count(*) INTO v_qtd FROM "Oficinas";

    IF v_qtd = 0 THEN
        RAISE EXCEPTION 'Nenhuma oficina cadastrada. Cadastre os dados da oficina no sistema e rode de novo.';
    ELSIF v_qtd > 1 THEN
        RAISE EXCEPTION 'Há % oficinas no banco; ajuste o script para escolher qual usar.', v_qtd;
    END IF;

    SELECT "Id" INTO v_oficina FROM "Oficinas";

    IF EXISTS (SELECT 1 FROM "Pecas" WHERE "OficinaId" = v_oficina AND "Codigo" = 'EX-001') THEN
        RAISE NOTICE 'Os dados de exemplo já existem. Nada foi inserido.';
        RETURN;
    END IF;

    -- ------------------------------------------------------------ Mecânicos
    INSERT INTO "Mecanicos" ("Id", "Nome", "Telefone", "Especialidade", "Ativo", "OficinaId") VALUES
        (gen_random_uuid(), 'Carlos Pereira',  '(11) 90000-1001', 'Motor e injeção eletrônica', true, v_oficina),
        (gen_random_uuid(), 'Juliana Martins', '(11) 90000-1002', 'Suspensão e freios',         true, v_oficina),
        (gen_random_uuid(), 'Rogério Alves',   '(11) 90000-1003', 'Elétrica automotiva',        true, v_oficina),
        (gen_random_uuid(), 'Marcos Lima',     '(11) 90000-1004', 'Ar-condicionado',            true, v_oficina);

    -- ------------------------------------------------------------- Clientes
    INSERT INTO "Clientes" ("Id", "Nome", "Telefone", "Email", "Ativo", "OficinaId") VALUES
        (c_ana,    'Ana Souza',      '(11) 90000-2001', 'ana.souza@example.com',      true, v_oficina),
        (c_bruno,  'Bruno Oliveira', '(11) 90000-2002', 'bruno.oliveira@example.com', true, v_oficina),
        (c_carla,  'Carla Mendes',   '(11) 90000-2003', 'carla.mendes@example.com',   true, v_oficina),
        (c_diego,  'Diego Rocha',    '(11) 90000-2004', 'diego.rocha@example.com',    true, v_oficina),
        (c_elaine, 'Elaine Costa',   '(11) 90000-2005', 'elaine.costa@example.com',   true, v_oficina),
        (c_fabio,  'Fábio Nunes',    '(11) 90000-2006', 'fabio.nunes@example.com',    true, v_oficina);

    -- ------------------------------------------------------------- Veículos
    INSERT INTO "Veiculos" ("Id", "Placa", "Marca", "Modelo", "Ano", "Ativo", "ClienteId", "OficinaId") VALUES
        (gen_random_uuid(), 'EXA1B23', 'Volkswagen', 'Gol 1.0',      '2018', true, c_ana,    v_oficina),
        (gen_random_uuid(), 'EXB2C34', 'Fiat',       'Argo Drive',   '2021', true, c_bruno,  v_oficina),
        (gen_random_uuid(), 'EXC3D45', 'Chevrolet',  'Onix LT',      '2020', true, c_carla,  v_oficina),
        (gen_random_uuid(), 'EXD4E56', 'Toyota',     'Corolla XEi',  '2019', true, c_diego,  v_oficina),
        (gen_random_uuid(), 'EXE5F67', 'Hyundai',    'HB20 Comfort', '2022', true, c_elaine, v_oficina),
        (gen_random_uuid(), 'EXF6G78', 'Honda',      'Civic EXL',    '2017', true, c_fabio,  v_oficina),
        (gen_random_uuid(), 'EXG7H89', 'Renault',    'Kwid Zen',     '2023', true, c_ana,    v_oficina),
        (gen_random_uuid(), 'EXH8I90', 'Ford',       'Ka SE',        '2016', true, c_diego,  v_oficina);

    -- ---------------------------------------------------------------- Peças
    -- Algumas com estoque abaixo do mínimo, para aparecerem no alerta de estoque
    CREATE TEMP TABLE pecas_exemplo ON COMMIT DROP AS
    SELECT gen_random_uuid() AS id, p.*
    FROM (VALUES
        ('EX-001', 'Óleo de motor 5W30 sintético (1 L)',  32.00,  54.90, 40, 10),
        ('EX-002', 'Filtro de óleo',                      18.50,  34.90, 25,  5),
        ('EX-003', 'Filtro de ar do motor',               24.00,  45.00, 15,  5),
        ('EX-004', 'Filtro de cabine (ar-condicionado)',  22.00,  42.00, 12,  4),
        ('EX-005', 'Pastilha de freio dianteira (jogo)',  85.00, 149.90,  8,  4),
        ('EX-006', 'Disco de freio dianteiro (par)',     210.00, 359.90,  4,  2),
        ('EX-007', 'Fluido de freio DOT 4 (500 ml)',      19.00,  36.00, 18,  6),
        ('EX-008', 'Vela de ignição',                     21.00,  39.90, 32,  8),
        ('EX-009', 'Correia dentada (kit)',              180.00, 319.00,  3,  2),
        ('EX-010', 'Bateria 60 Ah',                      380.00, 599.00,  2,  3),
        ('EX-011', 'Amortecedor dianteiro',              260.00, 449.00,  1,  2),
        ('EX-012', 'Lâmpada farol H4',                    15.00,  29.90, 20,  6)
    ) AS p(codigo, nome, custo, venda, estoque, minimo);

    INSERT INTO "Pecas" ("Id", "OficinaId", "Nome", "Codigo", "ValorCusto", "ValorVenda",
                         "QuantidadeEstoque", "EstoqueMinimo", "Ativa")
    SELECT id, v_oficina, nome, codigo, custo, venda, estoque, minimo, true
    FROM pecas_exemplo;

    -- Saldo inicial no histórico de estoque (igual ao cadastro pela tela)
    INSERT INTO "MovimentacoesEstoque" ("Id", "OficinaId", "PecaId", "Tipo", "Quantidade",
                                        "QuantidadeAnterior", "QuantidadePosterior",
                                        "OrdemServicoId", "Motivo", "UsuarioId", "UsuarioNome", "CriadoEm")
    SELECT gen_random_uuid(), v_oficina, id, 1, estoque, 0, estoque,
           NULL, 'Saldo inicial (dados de exemplo)', NULL, 'Dados de exemplo', now()
    FROM pecas_exemplo
    WHERE estoque > 0;

    RAISE NOTICE 'Inseridos: 4 mecânicos, 6 clientes, 8 veículos e 12 peças.';
END $$;
