# TODO — Migração de Propriedade de Dados: Usuário → Organização

**Objetivo:** tornar a **Organização** a dona dos dados financeiros e de referência,
mantendo o **Usuário** como identidade e autoria. Habilita finanças compartilhadas
(casal/família) e centraliza o isolamento multi-tenant, reduzindo superfície de IDOR.

**Status geral:** Em andamento — Fase 1: piloto `ContaBancaria` concluído (modelo + migration aplicada).
Próximo: replicar nas demais entidades.
**Última atualização:** 2026-12-08

## Legenda
- `[ ]` Pendente
- `[~]` Em andamento
- `[x]` Concluído
- `[!]` Bloqueado

> **Convenção de verificação:** não executar `dotnet build` (o app em execução trava as DLLs de
> `AppServer`/`AppCliente`). Cada tarefa é verificada por **instruções de teste manual** passadas
> pelo assistente.

---

## Fase 0 — Decisões (antes de tocar código)
- [x] Definir nomenclatura: criar `OrganizacaoId` (tenant) + `CriadoPorUsuarioId` (autoria)
- [x] Confirmar manutenção de `Categoria`/`Arquivo` como opcionais (global = `null`)
- [x] Confirmar escopo: `Usuario` permanece identidade/preferências

## Fase 1 — Modelo de dados (aditivo, não quebra nada)
Entidade piloto: **`ContaBancaria`**
- [x] Adicionar `OrganizacaoId` + navegação `Organizacao` em `ContaBancaria`
- [x] Adicionar `CriadoPorUsuarioId` + navegação em `ContaBancaria`
- [x] Configurar FK + índice no Map de `ContaBancaria`
- [x] Gerar migration (`20261207181340_ContaBancariaMigration`) — compilação OK
- [x] Aplicar migration (dev)
- [ ] Validar leitura/escrita básica da entidade

Replicar o padrão nas demais entidades:
- [ ] Agendamento
- [ ] AporteSonho
- [ ] Arquivo (opcional)
- [ ] CentroClassificacao
- [ ] ConciliacaoBancaria
- [ ] Categoria (opcional)
- [ ] DashboardMonitor
- [ ] ImportarArquivo
- [ ] MovimentoBancario
- [ ] Pessoa
- [ ] RegraImportacao
- [ ] Sonho

## Fase 2 — Backfill
- [ ] Escrever script SQL de backfill por tabela (derivar de `Usuario.OrganizacaoId`)
- [ ] Executar em dev e validar contagens
- [ ] Definir plano de rollback
- [ ] Documentar ordem de execução (backfill ANTES de mudar a leitura)

## Fase 3 — Chokepoints (comportamental)
- [ ] `ProprietarioAtual` → ler claim `OrganizacaoId` (hoje: `UsuarioId`)
- [ ] `BaseRepositorio.AplicarFiltroProprietarioAtual` → filtrar por `OrganizacaoId`
- [ ] `AtribuirItemAoUsuarioLogado` → setar `OrganizacaoId` + `CriadoPorUsuarioId`
- [ ] `ValidarPosseAttribute` / `PropriedadeValidacaoPosse` → apontar para `OrganizacaoId`
- [ ] Serviços que recebem `proprietarioId` explícito → alimentar com id de organização
- [ ] `RelatorioRepositorio` (filtros `ProprietarioId == ...`) → organização
- [ ] `ContaBancariaTrigger` (consulta por proprietário) → organização

## Fase 4 — Papel escopado à organização
- [ ] Adicionar `OrganizacaoId` em `Papel` (ou escopar via `UsuarioPapel`)
- [ ] Ajustar carga de roles/claims no token

## Fase 5 — Consolidação
- [ ] Tornar `OrganizacaoId` obrigatório
- [ ] Remover/renomear `ProprietarioId` → `CriadoPorUsuarioId`
- [ ] Definir índices definitivos em `OrganizacaoId`

## Fase 6 — Testes
- [ ] Atualizar `IsolamentoDadosUsuarioTest` (hoje afirma `ProprietarioId == usuário`)
- [ ] Manter/expandir `IsolamentoDadosOrganizacaoTest`
- [ ] Novo teste: usuários da MESMA organização compartilham dados; de organizações diferentes não

---

## Log de progresso
- **2026-12-08** — Criação do plano. Definido iniciar pela **Fase 1** com a entidade piloto
  `ContaBancaria` (aditivo e reversível).
- **2026-12-08** — Piloto `ContaBancaria`: adicionados `OrganizacaoId` e `CriadoPorUsuarioId`
  (nullable) na entidade, FK/índice no `ContaBancariaMap` e migration
  `20261207181340_ContaBancariaMigration` gerada. Compilação de `MinhaCarteira.Modelo` OK
  (build da solução completa bloqueado apenas por arquivo em uso do IIS Express).
  Pendente: aplicar a migration no banco.
- **2026-12-08** — Migration aplicada no banco (dev) pelo usuário. Decisões da Fase 0 (itens 2 e 3)
  fechadas. Adotada convenção: substituir `dotnet build` por instruções de teste manual, já que o
  app em execução bloqueia o build.
