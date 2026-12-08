# TODO — Migração de Propriedade de Dados: Usuário → Organização

**Objetivo:** tornar a **Organização** a dona dos dados financeiros e de referência,
mantendo o **Usuário** como identidade e autoria. Habilita finanças compartilhadas
(casal/família) e centraliza o isolamento multi-tenant, reduzindo superfície de IDOR.

**Status geral:** Em andamento — Fases 1 a 4 concluídas (modelo aditivo + backfill validado +
chokepoints migrados para Organização + papel escopado à organização). Fase 5 (consolidação):
**5.1 com código aplicado** — aguardando validação manual.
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
- [x] Validar leitura/escrita básica da entidade

Replicar o padrão nas demais entidades (lote, migration `20261207183252_PropriedadeParaOrganizacaoMigration`):
- [x] Agendamento
- [x] AporteSonho
- [x] Arquivo (opcional)
- [x] CentroClassificacao
- [x] ConciliacaoBancaria
- [x] Categoria (opcional)
- [x] DashboardMonitor
- [x] ImportarArquivo
- [x] MovimentoBancario
- [x] Pessoa
- [x] RegraImportacao
- [x] Sonho

## Fase 2 — Backfill (concluída)
- [x] Escrever script SQL de backfill por tabela (derivar de `Usuario.OrganizacaoId`)
- [x] Executar em dev e validar contagens
- [x] Definir plano de rollback
- [x] Documentar ordem de execução (backfill ANTES de mudar a leitura)

> Script versionado em `src/Arquivos/backfill_organizacao.sql`. Executado pelo usuário (dev) com
> sucesso. Resultado (total / sem_org / sem_autor): ContaBancaria 50/0/0, Agendamento 114/0/0,
> AporteSonho 0/0/0, Arquivo 1/0/0, Categoria 255/2/2, CentroClassificacao 33/0/0,
> ConciliacaoBancaria 7459/0/0, DashboardMonitor 12/0/0, ImportarArquivo 25/0/0,
> MovimentoBancario 7500/0/0, Pessoa 103/0/0, RegraImportacao 50/0/0, Sonho 0/0/0.
> As 2 linhas sem organização em `Categoria` são registros globais legítimos (`ProprietarioId` nulo).

## Fase 3 — Chokepoints (comportamental)
Ordem recomendada: **escrita primeiro (dual-write), depois leitura** — evita janela em que
registros novos ficam invisíveis.
- [x] **3.1 Escrita (dual-write):** preencher `OrganizacaoId` + `CriadoPorUsuarioId` na criação,
      mantendo `ProprietarioId`
      - `PadraoApiController.AtribuirItemAoUsuarioLogado`
      - Controllers AppCliente (`CategoriaPessoal`, `Categoria`, `InstituicaoFinanceira`)
      - Serviços (`ImportarArquivoServico`, `ConciliacaoBancariaServico`, `ImportacaoExtrato`)
      - `ContaBancariaRepositorio.Reordenar`
- [x] **3.2 Leitura base:** `ProprietarioAtual` → ler claim `OrganizacaoId`;
      `BaseRepositorio.AplicarFiltroProprietarioAtual` → refletir `OrganizacaoId`
- [x] **3.3 Filtros explícitos:** `ContaBancariaRepositorio`, `AgendamentoParcelaRepositorio`,
      `RelatorioRepositorio` (+ `RelatorioController` passar id de organização)
- [x] **3.4 Posse:** `ValidarPosseAttribute` / `PropriedadeValidacaoPosse` / `IdValidacaoPosse` →
      `OrganizacaoId`
- [x] **3.5 Trigger:** `ContaBancariaTrigger` (consulta por proprietário) → organização

## Fase 4 — Papel escopado à organização
Escopo escolhido: a **atribuição** (usuário↔papel) passa a ser por organização via
`OrganizacaoId` em `UsuarioPapel`; `Papel` **permanece** catálogo global (Admin/SuperAdmin).
- [x] **4.1 Entidade:** `UsuarioPapel.OrganizacaoId` (nullable) + navegação `Organizacao`
- [x] **4.2 Map:** FK + índice em `UsuarioPapelMap` + ajuste do seed
- [x] **4.3 Migration:** aditiva (coluna nullable + FK + índice + update do seed)
- [x] **4.4 Backfill:** `UsuarioPapel.OrganizacaoId = Usuario.OrganizacaoId`
- [x] **4.5 Escrita:** `PapelRepositorio.AtualizarUsuarios` grava `OrganizacaoId` e **escopa** a
      remoção/conferência pela organização corrente
- [x] **4.6 Leitura/claims:** `LoginServico` filtra papéis pela organização do usuário (`Login` e
      `AcessarComo`)

## Fase 5 — Consolidação
Objetivo: os dados passam a pertencer à **Organização** (`OrganizacaoId` = dono) e o **Usuário** fica como
identidade/autoria (`CriadoPorUsuarioId`). `ProprietarioId` (id de usuário) sai de cena.
Decisões de escopo: **migrar `Icone` também**; **purge completo (backend + ViewModels + Views)**.

> **Restrição de ordem (importante):** `ProprietarioId` é coluna `NOT NULL` com FK para `Usuario` nas
> entidades obrigatórias. Remover a propriedade do modelo **obriga** a remover a coluna na **mesma
> migration** (senão o INSERT deixa de preenchê-la e viola o `NOT NULL`). Por isso **5.2–5.5 formam um
> lote único** (não executar o app entre eles); **5.1** é independente e seguro (mantém o dual-write).
> **Pré-requisito de 5.5:** re-rodar `src/Arquivos/backfill_organizacao.sql` (idempotente) antes, pois
> registros criados após a Fase 2 (ex.: "Não classificada") podem ter `OrganizacaoId` nulo.

- [~] **5.1 Leitura/filtros → Organização** (mantém escrita de `ProprietarioId`; app segue executável)
      - `Definicao.Helper.Utils` e `AppCliente.Helper.Utils`: default `nomePropriedade` → `"OrganizacaoId"` (aplicado)
      - `ImportarArquivoServico`: filtros por `OrganizacaoId`; `Obter*Padrao` gravam
        `OrganizacaoId` + `CriadoPorUsuarioId`; `ImportarNotificacao` cria `MovimentoBancario` com organização (aplicado)
      - Diferido para o lote 5.2–5.5: check de posse do `importar-notificacao` (endpoint anônimo)
        precisa migrar de `ProprietarioId` para organização — o caller ainda não envia `OrganizacaoId`
- [ ] **5.2 Entidades + interfaces**
      - Remover `ProprietarioId` + navegação `Usuario Proprietario` das 11 obrigatórias e de `Arquivo`/`Categoria`
      - Remover `IProprietario` / `IProprietarioOpcional` (`IProprietario.cs`)
      - `Icone` → `IOrganizacaoOpcional`: `OrganizacaoId`/`Organizacao` + `CriadoPorUsuarioId`/`CriadoPorUsuario`; remove `ProprietarioId`
- [ ] **5.3 Maps**
      - Remover `HasOne(o => o.Proprietario)`/FK de `ProprietarioId` (`ConciliacaoBancariaMap`, `ImportarArquivoMap`)
      - `OrganizacaoId` obrigatório (`.IsRequired()`) nas 11 obrigatórias
      - `IconeMap`: FK + índice de `OrganizacaoId` (espelhar `ArquivoMap`)
- [ ] **5.4 UI (AppCliente)**
      - Remover `ProprietarioId` dos ViewModels e dos controllers (`ExecutarAntesSalvar`, `ValidarProprietarioCategoria`)
      - Remover `asp-for`/`DisplayFor` de `ProprietarioId` em Views/EditorTemplates/DisplayTemplates
- [ ] **5.5 Migration**
      - `DropForeignKey`/`DropIndex`/`DropColumn("ProprietarioId")` nas 12 tabelas
      - `Icone`: `AddColumn` `OrganizacaoId`/`CriadoPorUsuarioId` + FK + índice
      - `OrganizacaoId` → `NOT NULL` nas 11 obrigatórias (após re-rodar o backfill)
- [ ] **5.6 Índices definitivos** em `OrganizacaoId` (garantir cobertura em todas as entidades, incl. `Icone`)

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
- **2026-12-08** — Fase 1 concluída: entidades+map em lote (12) geraram a migration
  `20261207183252_PropriedadeParaOrganizacaoMigration` (12 tabelas, colunas nullable, índices e FKs
  para `Organizacao`/`Usuario`, `Down` presente). Total: **13 entidades** com `OrganizacaoId`/
  `CriadoPorUsuarioId`.
- **2026-12-08** — Fase 2 (backfill) concluída. Script versionado em
  `src/Arquivos/backfill_organizacao.sql` (transação única, idempotente, com passos de pré-checagem,
  validação e rollback). Usuário executou em dev: 26 colunas novas confirmadas e contagens
  validadas — `sem_org = 0` nas 11 tabelas com proprietário obrigatório; apenas 2 registros globais
  legítimos em `Categoria`. Backfill ocorre ANTES de mudar a leitura (Fase 3).
- **2026-12-08** — Fase 3 (chokepoints) concluída e validada pelo assistente no commit
  `8aca9e4`. Escrita faz dual-write (`OrganizacaoId` + `CriadoPorUsuarioId`, mantendo
  `ProprietarioId`); leitura base passa a usar a claim `OrganizacaoId` (`ProprietarioAtual`,
  `BaseRepositorio`); filtros explícitos (`ContaBancariaRepositorio`, `AgendamentoParcelaRepositorio`,
  `RelatorioRepositorio`/`RelatorioController`), posse (`ValidarPosseAttribute` default
  `OrganizacaoId`) e trigger (`ContaBancariaTrigger`) migrados. Correções aplicadas após revisão:
  `AtribuirItemAoUsuarioLogado` agora seta `CriadoPorUsuarioId`; `BaseRepositorio.ehOpcional` usa
  `IOrganizacaoOpcional`; `ImportarArquivoServico` usa `ProprietarioId` como autoria. Re-rodar o
  backfill (idempotente) após esta fase.
- **2026-12-08** — Fase 4 (papel escopado à organização) concluída e validada. Escopo escolhido:
  `OrganizacaoId` em `UsuarioPapel` (catálogo `Papel` segue global); `UsuarioPapel.OrganizacaoId`
  (nullable) + navegação, FK/índice no `UsuarioPapelMap` e seed ajustado, migration
  `20261208123937_UsuarioPapelOrganizacaoMigration`; script de backfill estendido com
  `UPDATE "UsuarioPapel"` (dentro da transação); `PapelRepositorio.AtualizarUsuarios` grava
  `OrganizacaoId` e **escopa** remoção/conferência pela organização corrente; `LoginServico` filtra
  papéis pela organização do usuário em `Login` e `AcessarComo`. Correções após revisão: vínculo
  novo passa a gravar `OrganizacaoId` (evitava duplicatas e papel sem efeito no JWT) e filtro
  adicionado ao `AcessarComo`.
- **2026-12-08** — Fase 5 / **5.1 (leitura/filtros → Organização)** com código aplicado: default de
  `AdicionarFiltroProprietario`/`...Opcional` → `"OrganizacaoId"` nos `Utils` de `Definicao` e
  `AppCliente`; `ImportarArquivoServico` passa a filtrar regras/movimento-similar/padrões por
  organização, grava `OrganizacaoId` + `CriadoPorUsuarioId` nos padrões ("Não classificada") e cria
  o `MovimentoBancario` da notificação já com organização (derivada da conta). Mantido o check de
  posse por `ProprietarioId` no `importar-notificacao` (caller anônimo ainda não envia `OrganizacaoId`);
  migração desse check fica no lote 5.2–5.5. Escrita de `ProprietarioId` preservada (dual-write).

---

## Handoff — Como retomar em outra estação/conta

**Fonte de verdade:** este `todo.md`. O histórico da conversa **não** acompanha; o plano, as
convenções e o log de progresso, **sim**.

**1. Levar o código (na estação atual):** a branch `featReorganizacao` ainda não está no remoto.
```powershell
git push -u origin featReorganizacao
```

**2. Na outra estação / outra conta:**
```powershell
git clone <url-do-repo>
cd MinhaCarteira
git checkout featReorganizacao
```

**3. O que NÃO vem pelo git (reconfigurar manualmente):**
- String de conexão / secrets: `appsettings.Development.json`, `user-secrets`, variáveis de ambiente.
- O banco de dev (migrations aplicadas + backfill) — é local.

**4. Reconstruir o banco na nova estação:**
```powershell
# aplica as 3 migrations aditivas (ContaBancariaMigration + PropriedadeParaOrganizacaoMigration + UsuarioPapelOrganizacaoMigration)
dotnet ef database update --project <projeto-Modelo> --startup-project <projeto-AppServer>
```
Depois rodar `src/Arquivos/backfill_organizacao.sql` (idempotente, com passos de validação/rollback).

**5. Prompt de bootstrap para a nova conta:**
> Continuo a migração Usuário → Organização no MinhaCarteira, branch `featReorganizacao`. O plano
> mestre é o `todo.md` na raiz — leia-o primeiro. Fases 0–3 validadas no commit `8aca9e4`; Fase 4
> (papel escopado à organização) concluída e validada (a comitar). Convenção: **não rodar
> `dotnet build`** (o app em execução trava as DLLs); validar por teste manual. Próximo: Fase 5
> (consolidação).
