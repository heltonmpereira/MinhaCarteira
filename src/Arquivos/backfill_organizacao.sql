-- ============================================================================
-- Backfill: Propriedade de dados (ProprietarioId) -> Organizacao
-- Fase 2 da migracao Usuario -> Organizacao
--
-- Contexto:
--   A Fase 1 (migration aditiva) criou as colunas "OrganizacaoId" e
--   "CriadoPorUsuarioId" (uuid, nullable) nas tabelas de negocio.
--   Este script as preenche a partir do usuario dono atual:
--       OrganizacaoId       = Usuario.OrganizacaoId do dono atual
--       CriadoPorUsuarioId  = valor atual de ProprietarioId (preserva autoria)
--
-- Pre-requisitos:
--   1) A migration em lote (20261207183252_PropriedadeParaOrganizacaoMigration)
--      precisa estar aplicada (rode o Passo 0 para confirmar).
--   2) Executar ANTES de a leitura do app passar a usar OrganizacaoId (Fase 3).
--
-- Idempotente: pode ser re-executado sem efeito colateral.
-- O script NAO altera "ProprietarioId".
-- ============================================================================

-- ----------------------------------------------------------------------------
-- Passo 0 - Confirmar que as colunas existem (migration aplicada)
-- Esperado: 26 linhas (13 tabelas x 2 colunas)
-- ----------------------------------------------------------------------------
SELECT table_name, column_name
FROM information_schema.columns
WHERE column_name IN ('OrganizacaoId','CriadoPorUsuarioId')
  AND table_name IN ('ContaBancaria','Agendamento','AporteSonho','Arquivo','Categoria',
                     'CentroClassificacao','ConciliacaoBancaria','DashboardMonitor',
                     'ImportarArquivo','MovimentoBancario','Pessoa','RegraImportacao','Sonho')
ORDER BY table_name, column_name;

-- ----------------------------------------------------------------------------
-- Passo 1 - Baseline: contagem total e quantas linhas estao sem organizacao
-- Guarde a coluna "total" de cada tabela para comparar com o Passo 3.
-- ----------------------------------------------------------------------------
SELECT 'ContaBancaria' AS tabela, COUNT(*) AS total, COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) AS sem_org FROM "ContaBancaria"
UNION ALL SELECT 'Agendamento',        COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "Agendamento"
UNION ALL SELECT 'AporteSonho',        COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "AporteSonho"
UNION ALL SELECT 'Arquivo',            COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "Arquivo"
UNION ALL SELECT 'Categoria',          COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "Categoria"
UNION ALL SELECT 'CentroClassificacao',COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "CentroClassificacao"
UNION ALL SELECT 'ConciliacaoBancaria',COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "ConciliacaoBancaria"
UNION ALL SELECT 'DashboardMonitor',   COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "DashboardMonitor"
UNION ALL SELECT 'ImportarArquivo',    COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "ImportarArquivo"
UNION ALL SELECT 'MovimentoBancario',  COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "MovimentoBancario"
UNION ALL SELECT 'Pessoa',             COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "Pessoa"
UNION ALL SELECT 'RegraImportacao',    COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "RegraImportacao"
UNION ALL SELECT 'Sonho',              COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL) FROM "Sonho";

-- Checagem de integridade: linhas cujo ProprietarioId nao existe em Usuario.
-- Continuam com OrganizacaoId nulo apos o backfill (sinal de dado inconsistente).
SELECT 'MovimentoBancario' AS tabela, COUNT(*) AS orfaos
FROM "MovimentoBancario" t LEFT JOIN "Usuario" u ON u."Id" = t."ProprietarioId" WHERE u."Id" IS NULL
UNION ALL SELECT 'ContaBancaria', COUNT(*) FROM "ContaBancaria" t LEFT JOIN "Usuario" u ON u."Id" = t."ProprietarioId" WHERE u."Id" IS NULL
UNION ALL SELECT 'Pessoa', COUNT(*) FROM "Pessoa" t LEFT JOIN "Usuario" u ON u."Id" = t."ProprietarioId" WHERE u."Id" IS NULL;

-- ----------------------------------------------------------------------------
-- Passo 2 - Backfill (transacao unica, atomica)
-- Observacao: "Arquivo" e "Categoria" tem ProprietarioId opcional (registros
-- globais = NULL). O INNER JOIN por igualdade ja ignora essas linhas, que
-- permanecem com OrganizacaoId nulo - comportamento esperado.
-- ----------------------------------------------------------------------------
BEGIN;

UPDATE "ContaBancaria" t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "Agendamento"  t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "AporteSonho"  t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "Arquivo"      t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "Categoria"    t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "CentroClassificacao" t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "ConciliacaoBancaria" t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "DashboardMonitor"    t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "ImportarArquivo"     t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "MovimentoBancario"   t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "Pessoa"              t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "RegraImportacao"     t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";
UPDATE "Sonho"               t SET "OrganizacaoId" = u."OrganizacaoId", "CriadoPorUsuarioId" = t."ProprietarioId" FROM "Usuario" u WHERE u."Id" = t."ProprietarioId";



UPDATE "UsuarioPapel" up
SET "OrganizacaoId" = u."OrganizacaoId"
FROM "Usuario" u
WHERE up."UsuarioId" = u."Id"
  AND up."OrganizacaoId" IS NULL;

COMMIT;

-- ----------------------------------------------------------------------------
-- Passo 3 - Validacao pos-backfill
-- Criterios de aceite:
--   total     = igual ao Passo 1 (nenhuma linha perdida)
--   sem_org   = 0 nas 11 tabelas com ProprietarioId obrigatorio
--   sem_org   em "Arquivo"/"Categoria" = registros globais legitimos
--   sem_autor = 0 (todo ProprietarioId preenchido virou autoria)
-- ----------------------------------------------------------------------------
SELECT 'ContaBancaria' AS tabela, COUNT(*) AS total,
       COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL)  AS sem_org,
       COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) AS sem_autor FROM "ContaBancaria"
UNION ALL SELECT 'Agendamento',        COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "Agendamento"
UNION ALL SELECT 'AporteSonho',        COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "AporteSonho"
UNION ALL SELECT 'Arquivo',            COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "Arquivo"
UNION ALL SELECT 'Categoria',          COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "Categoria"
UNION ALL SELECT 'CentroClassificacao',COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "CentroClassificacao"
UNION ALL SELECT 'ConciliacaoBancaria',COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "ConciliacaoBancaria"
UNION ALL SELECT 'DashboardMonitor',   COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "DashboardMonitor"
UNION ALL SELECT 'ImportarArquivo',    COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "ImportarArquivo"
UNION ALL SELECT 'MovimentoBancario',  COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "MovimentoBancario"
UNION ALL SELECT 'Pessoa',             COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "Pessoa"
UNION ALL SELECT 'RegraImportacao',    COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "RegraImportacao"
UNION ALL SELECT 'Sonho',              COUNT(*), COUNT(*) FILTER (WHERE "OrganizacaoId" IS NULL), COUNT(*) FILTER (WHERE "CriadoPorUsuarioId" IS NULL) FROM "Sonho";

-- ----------------------------------------------------------------------------
-- Passo 4 - Rollback (se necessario)
-- O backfill so escreve nas colunas novas, entao reverter e limpar ambas.
-- Nao afeta "ProprietarioId" nem a autoria original.
-- ----------------------------------------------------------------------------
-- BEGIN;
-- UPDATE "ContaBancaria"     SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "Agendamento"       SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "AporteSonho"       SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "Arquivo"           SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "Categoria"         SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "CentroClassificacao" SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "ConciliacaoBancaria" SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "DashboardMonitor"  SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "ImportarArquivo"   SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "MovimentoBancario" SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "Pessoa"            SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "RegraImportacao"   SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- UPDATE "Sonho"             SET "OrganizacaoId" = NULL, "CriadoPorUsuarioId" = NULL;
-- COMMIT;