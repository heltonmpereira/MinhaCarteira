# TODO — MinhaCarteira

> Backlog incremental do sistema MinhaCarteira.
> Convenção: `[ ]` pendente · `[~]` em andamento · `[x]` concluído.

---

## Histórico — Busca Global (concluído)

- [x] **Fases 0–8** Busca global na tela inicial (Definição → Serviço → API → Refit → ViewModels → Controller → Views → Validação).
- [x] **Fase 9** Mover o formulário de busca para a barra superior (navbar), redirecionando para a Home com `?termo=`.
- [x] **P1** Corrigir rota de Categoria (`CategoriaPessoal`, `Area = ""`).

---

## Histórico — Tenancy por Organização (concluído)

> Migração da posse dos dados de **usuário** (`ProprietarioId`) para **organização**
> (`OrganizacaoId` + `CriadoPorUsuarioId`), via interfaces `IOrganizacao` / `IOrganizacaoOpcional`.
> Exceção: `Icone` mantém `ProprietarioId` (avatares/apresentação).

- [x] **Fases 1–2** Adição da `Organizacao` nas entidades + migration aditiva
      (`PropriedadeParaOrganizacaoMigration`) e backfill idempotente (`Arquivos/backfill_organizacao.sql`).
- [x] **Fase 3** Contexto lê a claim `OrganizacaoId` (`ProprietarioAtual`/`MinhaCarteiraContext`);
      ajustes na checagem de proprietário.
- [x] **Fase 4** Papel escopado à organização (`UsuarioPapelOrganizacaoMigration`) e validação de
      posse por `OrganizacaoId` no `PadraoApiController` (`IdValidacaoPosse`/`PropriedadeValidacaoPosse`).
- [x] **Fase 5.1** Isolamento por organização no `BaseRepositorio` e nos helpers de filtro
      (`AdicionarFiltroProprietario[Opcional]` com `nomePropriedade = "OrganizacaoId"`).
- [x] **Fase 5.2** Remoção do vínculo por usuário nas entidades (`IProprietario`/`IProprietarioOpcional`,
      `ProprietarioId`/`Proprietario`), mapas e serviços — migração para `CriadoPorUsuarioId`.
- [x] **Fase 5.3** Limpeza de `ProprietarioId` nos ViewModels, EditorTemplates/DisplayTemplates e
      controllers; testes de isolamento atualizados (`IsolamentoDadosUsuarioTest`/`IsolamentoDadosOrganizacaoTest`).
- [x] **Fase 5.4** Migration `RemoverProprietarioIdMigration` gerada (dropa as colunas `ProprietarioId`
      das tabelas de negócio, preservando `Icone`).
- [x] **Fase 5.5** Aplicar a migration no banco (`dotnet ef database update`).

---

## Histórico — Registro com Organização e Convites (concluído)

> Novo usuário cria a conta, é encaminhado para cadastrar sua organização (da qual é administrador)
> e pode cadastrar novos usuários ou convidá-los por link manual.

- [x] **Fase A** Relação Organização 1:N usuários (`UsuarioMap`/`OrganizacaoMap`) + migration
      `OrganizacaoMultiplosUsuariosMigration`.
- [x] **Fase B** Wizard de registro em 2 passos (conta + organização) com sessão
      (`Registrar`/`RegistrarOrganizacao`), login automático e claim `OrganizacaoId`.
- [x] **Fase C** `UsuarioController.Incluir` (API) vincula o usuário à organização do admin logado.
- [x] **Fase D** Convites de organização: entidade `ConviteOrganizacao`, repositório/serviço, migration
      `ConviteOrganizacaoMigration`, endpoints públicos (`login/convite/{token}` e `login/aceitar-convite`),
      CRUD Admin (Refit + controller + views + menu) exibindo o link de convite para envio manual.
- [x] **Fase E** Build da solução (0 avisos / 0 erros).

---

## Histórico — Organização obrigatória nas entidades de negócio (concluído)

> Torna `OrganizacaoId` não-nulável nas entidades que obrigatoriamente pertencem a uma organização,
> mantendo opcionais as que legitimamente podem ser globais (`Categoria`, `Arquivo`) e preservando
> `CriadoPorUsuarioId` como nulável.

- [x] **Fase A** `IOrganizacao` com `Guid OrganizacaoId` (obrigatório) e `Guid? CriadoPorUsuarioId`;
      `IOrganizacaoOpcional` mantém ambos nuláveis.
- [x] **Fase B** 12 entidades obrigatórias (`Agendamento`, `ConviteOrganizacao`, `ContaBancaria`,
      `ConciliacaoBancaria`, `CentroClassificacao`, `AporteSonho`, `MovimentoBancario`, `Sonho`,
      `RegraImportacao`, `DashboardMonitor`, `Pessoa`, `ImportarArquivo`) com `OrganizacaoId` `Guid`,
      com `.IsRequired()` nos respectivos mapas.
- [x] **Fase C** Propagação do tipo `Guid` nos consumidores: `PadraoApiController.AtribuirItemAoUsuarioLogado`,
      `ConviteOrganizacaoRepositorio`/`ConviteOrganizacaoServico`, `ImportarArquivoServico`/`ImportacaoExtrato`,
      `ConciliacaoBancariaServico`/`AgendamentoServico`/`MovimentoBancarioServico` e interfaces,
      `FileUploadModel` + `ImportarArquivoController`.
- [x] **Fase D** Migration `OrganizacaoObrigatoriaMigration` com backfill de nulos para a organização do
      admin (`7e0a9204-f672-11ed-9ae1-0fc4e648d876`) antes do NOT NULL nas 12 tabelas.
- [x] **Fase E** Build da solução (0 erros) e snapshot do modelo consistente.

---

## Histórico — Testes E2E pelo AppCliente (concluído)

> Testes de integração que exercitam o fluxo real **AppCliente (MVC) → Refit → AppServer (API)**,
> com `WebApplicationFactory` para o AppCliente e um `TestServer` do AppServer sobre PostgreSQL em
> container (`Testcontainers`). Cobre o núcleo do site (fora Admin e importação de arquivo).

- [x] **Infra** `ServidorApiFactory`/`AppClienteFactory`/`TestFixtureAppCliente` e redirecionamento dos
      clientes Refit do AppCliente para o `TestServer` da API; helpers `ClienteWeb` (GET/POST com
      antiforgery, POST JSON, `ObterTodos`, extração de ids) e `FabricaEntidadesTeste`.
- [x] **Autenticação** `FluxoRegistroLoginTest` (registro em 2 passos + login).
- [x] **CRUD por entidade** (`CrudPessoaTest`, `CrudCentroClassificacaoTest`, `CrudCategoriaPessoalTest`,
      `CrudContaBancariaTest`, `CrudDashboardMonitorTest`, `CrudMovimentoBancarioTest`,
      `CrudAgendamentoTest`, `CrudSonhoTest`).
- [x] **Ações específicas** Conta Bancária (prioridade, saldos, reordenar, deletar/reativar), Movimento
      Bancário (transferir/conciliar/remover transferência), Agendamento (pagar/restaurar/conciliar/alterar/
      estender/deletar parcela) e Sonho (aportar/remover aporte).
- [x] **Suíte verde** 14 testes aprovados (0 falhas).

---

## Estratégia da repaginação

- **Objetivo:** repaginar o app **mobile-first** (celulares, tablets e desktop) com apelo visual e boa usabilidade.
- **Etapa 1 (atual):** trabalhar **design** (fundação visual, layout responsivo, dashboards, listas e formulários).
- **Etapa 2 (futura):** criar o módulo **Sonhos/Planos** (metas, acompanhamento de progresso, gamificação).
- **Priorização:** por **impacto × esforço**, começando pela fundação que destrava as demais fases.

---

## Fase 10 — Fundação de Design (design system leve)

> Pré-requisito das fases seguintes: base visual reutilizável (tokens + componentes).

- [x] **T10.1** Auditoria de design: catalogar cores, tipografia, espaçamentos e componentes atuais e listar
      duplicações (ex.: lógica de cor em `ValorMonetario.cshtml` e o `ViewBag.ClasseBotao`).
      → Concluída: sem tokens próprios; cor de valor duplicada em `ValorMonetario.cshtml`; tema via `switchClass`.
- [x] **T10.2** Definir paleta semântica (receita/despesa/neutro/alerta/info) em **CSS custom properties**
      (`:root` e `[data-bs-theme=dark]`), aplicando a claro/escuro.
      → `wwwroot/css/design-tokens.css` criado e referenciado no `_Layout`; camada de aplicação no shell
        (`content-wrapper`/`.card`) para primeira mudança visível.
- [x] **T10.3** Padronizar escala de tipografia e espaçamento em tokens.
      → Tokens `--mc-fs-*`, `--mc-fw-*`, `--mc-space-*` e aplicação base (body + headings) + utilitário `.mc-num`.
- [x] **T10.4** Ajustar componentes base: botão, card/KPI, chip, tabela e input (estados hover/focus/disabled).
      → Card/KPI concluído (`.mc-kpi` + `.mc-section-title`) aplicado na Home (`_PartialResumo.cshtml`).
      → **Botão** concluído: base (raio, peso, transição), `focus-visible` com anel da marca, `disabled`,
        e variantes `primary`/`outline-primary`/`link` alinhadas aos tokens.
      → **Chip** concluído: `.chip` dos filtros alinhado aos tokens (superfície/borda/sombra, botão de fechar
        e ícone do operador); markup limpo em `_PartialFiltro.cshtml`.
      → **Tabela** concluído: `.table` normalizada aos tokens (cores, bordas, linhas zebradas/hover),
        sobrepondo `table-dark`/`table-light`, com cabeçalho em tom `muted`.
      → **Input** concluído: `form-control`/`form-select`/`form-label`/`input-group-text`/`form-check-input`
        alinhados aos tokens (superfície, borda, placeholder, foco com anel da marca, estados disabled/readonly).
- [x] **T10.5** Trocar o mecanismo de tema (remover `switchClass` do jQuery UI) por classe/atributo único + CSS variables.
      → `theme.js`: `switchTheme` agora só alterna `data-bs-theme` + `.dark-mode` no body (evento `themeChanged` e cookie preservados).
      → `design-tokens.css`: camada do cabeçalho (`.main-header.navbar` + breadcrumb) respondendo a `data-bs-theme`.
      → Removidos `bg-light` residuais dos selects (`_PartialFiltro.cshtml`, `DashboardMonitorViewModel.cshtml`).

## Fase 11 — Layout & Navegação responsiva (mobile-first)

- [x] **T11.1** Bottom navigation no mobile (Home, Movimento, Agendamento, +Novo, Mais).
      → `.mc-bottomnav` em `_Layout.cshtml` (visível `< lg`), com item ativo por controller; `+Novo` usa `ViewData["LinkNovo"]` (fallback `MovimentoBancario/Incluir`); "Mais" abre o menu (`data-widget="pushmenu"`).
- [x] **T11.2** Sidebar adaptativa/drawer + quick-add global.
      → Drawer mobile: fundo escurecido (`.mc-drawer-backdrop`, fecha ao toque) e menu fecha automaticamente ao navegar.
      → Quick-add global: FAB (`.mc-quickadd`) visível em `>= lg` (no mobile o "+Novo" da barra inferior cobre), com atalhos de criação (Movimento, Agendamento, Conta, Categoria, Pessoa, Monitor). Tokens de `dropdown` aplicados.
- [x] **T11.3** Command palette (Ctrl+K) reaproveitando a busca global.
      → Modal `#mcCommandPalette` (Bootstrap) aberto por `Ctrl+K`/`Cmd+K` (só autenticado): input reaproveita a busca global (Enter → `Home?termo=`) + lista "ir para" (Home, Movimento, Agendamento, Conta, Categoria, Pessoa, Monitor, Relatórios). Tokens de `modal` e `.mc-command` aplicados. Gatilho visual fica no T11.4.
- [x] **T11.4** Navbar responsiva (colapsar busca/breadcrumb no mobile).
      → Breadcrumb e busca inline ocultos em `< lg` (`d-none d-lg-*`); no mobile entra um botão-lupa que abre a command palette. Em `>= xl` o campo de busca exibe a dica `Ctrl K` (clicável). Fecha a Fase 11.

## Fase 12 — Home / Dashboard repaginado

- [x] **T12.1** Faixa de KPIs (saldo, entradas, saídas, projeção, net worth) com indicador de tendência.
      → `_PartialResumo.cshtml` reescrito: 5 KPIs (Patrimônio, Entradas, Saídas, Saldo do mês, Projeção) em `.mc-kpi`; barra de progresso realizada÷prevista; chip de tendência `.mc-kpi__trend--up/down` (cor por sinal). Grid `col-12 col-sm-6 col-lg-4 col-xl`.
- [x] **T12.2** Orçamento por categoria (reuso dos Monitores) com barras e cores de estado.
      → `_PartialMonitores.cshtml` repaginado: cards `.mc-budget` (ícone da categoria, título, % e barra de estado `ok`/`warning`/`over`), valores planejado×realizado, modal de detalhes preservado. Paginação de meses com tokens (`.mc-month--active`). Seção renomeada "Orçamento por categoria" + link "Gerenciar monitores".
- [x] **T12.3** Gráficos (fluxo do mês, evolução de saldo) com Chart.js.
      → Nova seção "Análise do mês" na Home: `_PartialGraficos.cshtml` (dois cards `.mc-chart`) +
        `home-graficos.js` (Chart.js lendo os tokens via `getComputedStyle`). Gráfico de **Fluxo do mês**
        (barras Entradas/Saídas × Previsto/Realizado) e **Evolução do saldo** (linha acumulado realizado ×
        planejado). Ação `HomeController.PartialGraficos(id)` reúne o resumo + `Relatorio.EvolucaoSaldo`.
        Recarrega junto do seletor de meses e redesenha no evento `themeChanged`.
- [x] **T12.4** Skeletons de carregamento (substituir os textos "Carregando...").
      → Componente `.mc-skeleton` (variantes + shimmer, com `prefers-reduced-motion`) em `design-tokens.css`.
        `Index.cshtml`: placeholders viram `<template>` (contas/resumo/monitores/gráficos) e o helper
        `mcMostrarSkeleton` injeta o skeleton antes do `.load()`, tanto no carregamento inicial quanto na
        troca de mês de `carregarMonitores`. Removidos os blocos `#loadingResumo`/`#loadingMonitor` (que tinham
        id duplicado entre partials).
- [x] **T12.5** Estados vazios desenhados.
      → Componente `.mc-empty` (ícone, título, texto, ação) em `design-tokens.css`. Aplicado em
        `_PartialResumo` (sem movimentos no mês), `_PartialMonitores` (sem orçamento monitorado) e
        `_PartialContasBancarias` (sem contas na tela inicial, agora também exibindo erro via `Item2`).
        Corrigidos os tuples de erro do `HomeController.PartialContasBancarias` (antes incompatíveis com o model).

## Fase 13 — Listas & Formulários

- [x] **T13.1** Extratos em cards no mobile (tabela no desktop).
      → `MovimentoBancarioTabelaExtratoMovel` reescrito de tabela para lista de cards `.mc-mov` (ícone da
        categoria, descrição, pessoa|centro, data, valor colorido por sinal, kebab e *flags* de conciliado/
        transferência). Totais (Entradas/Saídas/Total) em `.mc-mov-totais`. Barra de ordenação `.mc-sortbar`
        reaproveita `asp-cabecalho` (mesma mecânica); `paginacao.js` passou a ligar o sort também em
        `.mc-sortbar a`. Template desktop (`MovimentoBancarioTabelaExtrato`) mantido intacto.
- [x] **T13.2** Agrupar por data + cabeçalho fixo + filtros rápidos por chip.
      → `MovimentoBancarioTabelaExtratoMovel` agora agrupa os cards por dia (`.mc-mov-groups`/`.mc-mov-group`)
        com cabeçalho *sticky* `.mc-mov-group__header` (rótulo "Hoje"/"Ontem"/data) exibindo o subtotal do dia;
        cada card mostra apenas o horário. Adicionada a `.mc-chipbar` com os chips Todos/Entradas/Saídas que
        injetam um `GrupoFiltro` de `TipoMovimento` no `FiltroJson` (via servidor, preservando paginação e
        totais) e reenviam o `formBusca`. O valor é enviado como string ("0" Débito / "1" Crédito) porque o
        filtro genérico converte o texto para o tipo do enum — número lançaria `InvalidCastException`
        (verificado com um teste isolado do `Dhani.Utilitarios`). Escopo restrito ao Movimento Bancário mobile.
- [x] **T13.3** Ações em menu "kebab" (reduzir poluição de botões na tabela).
      → Tabelas desktop de Movimento Bancário e de Agendamento passaram a agrupar as ações num único menu
        "kebab" (`.dropdown` + `fa-ellipsis-vertical`), substituindo a fileira de `icon-link`/botões soltos
        por itens `.dropdown-item` com rótulo textual e ícone. No Agendamento as ações de status
        (Pagar/Conciliar/Desfazer) ficam no topo, seguidas de Alterar/Clonar/Estender e, por fim,
        Remover parcela/agendamento após um divisor. Anexos do Movimento entraram no mesmo menu.
        Menu alinhado à direita (`dropdown-menu-end`). A linha de parcela mobile
        (`LinhaAgendamentoParcelaViewModel`) permaneceu inalterada.
- [x] **T13.4** Formulários em seções/stepper + validação inline + autosave.
      → EditorTemplates de Movimento Bancário (`MovimentoBancarioViewModel`) e Agendamento
        (`AgendamentoViewModel`) reorganizados em uma página única com seções em cards
        (`<section class="mc-form-section">` + `.mc-form-section__title`): *Detalhes*,
        *Classificação*, e (Movimento) *Anexos* + *Observação*. Em `AlterarParcela.cshtml` os switches
        (`AlterarAPenasEstaParcela`/`DespesaOpcional`) foram agrupados numa seção *Opções*. Os `asp-for`,
        `asp-validation-for`, ids (`#txtPessoa`, `#txtCategoria`, `#intervalo`, `#numeroParcelas`,
        `#arquivos-container` etc.) e a ordem exigida por `agendamentoView.js`, `cadastroAutoComplete.js`
        e `selecionarArquivos.js` foram preservados. Adicionadas as ações em `.mc-form-actions` e estilos de
        validação inline (`.input-validation-error` borda `--mc-expense`, `.field-validation-error`
        inline) em `design-tokens.css`. Criado `wwwroot/js/views/rascunhoFormulario.js` (CSP-safe):
        autosave em `localStorage` dos campos editáveis de formulários marcados com `data-rascunho`
        (Movimento e Agendamento, Incluir e Alterar), com restauração não invasiva (aviso + botão
        *Descartar rascunho*) e limpeza do rascunho após envio. Campos de anexos e `textarea` (TinyMCE)
        ficam de fora do rascunho para evitar conflitos.

## Fase 14 — Acessibilidade & Feedback

- [x] **T14.1** `alt`/`aria-label`, skip-link e revisão de contraste.
      → **Skip-link** "Pular para o conteúdo" (`.mc-skip-link`) no `_Layout` + `<main id="conteudo" tabindex="-1">`;
        `aria-label` na navbar, breadcrumb, menu lateral, `pushmenu`, botão de busca, botão de tema
        (virou `<button>` com `aria-label`, icon decorativo `alt=""`), botões de copiar/fechar alertas e
        kebab do agendamento mobile; `alt` nos ícones que faltavam (categoria/pessoa e preview de ícone) e
        `alt=""` nos ícones decorativos (cloud de upload). O chip de filtro virou `<button>` acessível
        (removeu o id duplicado `#btnRemoverFiltro`). **Contraste:** `--mc-text-muted` escurecido
        (`#626d80`, ≥ 4.5:1) e texto escuro sobre superfícies `.bg-info` (banner da Home e cabeçalho dos
        resultados da busca ficavam ilegíveis no tema escuro).
- [x] **T14.2** `aria-live` nos resultados dinâmicos (busca global).
      → `#divResultadoBusca` recebeu `role="status" aria-live="polite"` e `aria-busy` enquanto o resultado
        é carregado via `load`, sendo liberado no callback (e ao limpar a busca), de modo que leitores de
        tela anunciem "Buscando por ..." e, em seguida, os resultados.
- [x] **T14.3** Toasts e microinterações.
      → Componente `.mc-toast-stack`/`.mc-toast` (+ variantes success/error/warning/info, animação de
        entrada/saída com `prefers-reduced-motion`) em `design-tokens.css`; helper `mcToast(mensagem,
        { tipo, titulo, duracao })` em `site.js` (CSP-safe: DOM via `createElement`, sem estilos/eventos
        inline) já ligado ao botão "copiar detalhes do erro". Microinterações de toque (`:active`) em
        botões, FAB de ação rápida, cards de orçamento e bottom nav.

## Fase 15 (futuro) — Módulo Sonhos/Planos

> Estratégia pós-design: metas com acompanhamento de progresso, cofrinhos, gamificação leve e notificações.

- [x] **T15.1** Definir modelo de dados (meta/plano, valor-alvo, prazo, aportes, progresso).
      → Entidades `Sonho` (Nome, Descricao, ValorAlvo, ValorAportado, Prazo) e `AporteSonho` (SonhoId,
        Valor, Data, Observacao) com mapas próprios (`ToTable`), repositórios, serviços e CRUD completo nas
        cinco camadas (Modelo → Definição → Serviço → AppServer → Refit → AppCliente), DI registrada e
        migration `20261205001941_SonhoAporteSonho` (tabelas `Sonho`/`AporteSonho` com FK e índice) aplicada.
        `ValorAportado` é desnormalizado e sincronizado pelo `AporteSonhoServico` via `SomarPorSonho`.
- [x] **T15.2** Tela de metas + acompanhamento visual de progresso.
      → Menu "Sonhos & Planos" (`_MenuLateral`), listagem em cards (`.mc-goal`) com barra de progresso (classe
        `.wNpct`), percentual, aportado/alvo, prazo e menu "kebab" (Alterar/Clonar/Remover). Tela de detalhes
        com o cofrinho: formulário de aporte manual (Valor/Data/Observação) e tabela de aportes com remoção,
        além de `PercentualConcluido`/`ValorRestante` calculados no `SonhoViewModel`. EditorTemplate/DisplayTemplate
        e formulários com `data-rascunho` (autosave) e `.mc-form-section`. Estilos em `design-tokens.css`.
- [x] **T15.3** Gamificação (streaks, conquistas, marcos).
      → Calculada em tempo real (sem novas tabelas) pelo `GamificacaoSonhoHelper` a partir de `Sonho`/`AporteSonho`:
        streak de meses consecutivos poupando, 7 conquistas (primeiro aporte, cofrinho firme, disciplina, meta
        concluída, colecionador, aporte significativo, poupador dedicado) com progresso. Modelo `SonhoGamificacao`
        na Definição, espelho `SonhoGamificacaoViewModel` no AppCliente, `ObterGamificacao()` no `ISonhoServico`
        (via `ObterTodos()` nos repositórios) e endpoint `[HttpGet("gamificacao")]` no AppServer + `ISonhoRefit`.
        Painel (`.mc-streak`/`.mc-achievements`/`.mc-achievement`) extraído no partial
        `Views\Sonho\_PartialGamificacao.cshtml` e renderizado em `Index.cshtml` e `Detalhes.cshtml`
        (ambos via `CarregarGamificacao()`); estilos adicionados ao `design-tokens.css`.
- [x] **T15.4** Notificações/lembretes de aporte e conquistas.
      → Avisos in-app gerados em tempo real pelo `GamificacaoSonhoHelper.MontarAvisos` (sem metas, meta concluída,
        streak interrompido, mês sem aporte, prazo vencido/próximo em ≤30d e progresso ≥75%), com tipo
        `info`/`sucesso`/`alerta`. Renderizados em `.mc-notices`/`.mc-notice` (na listagem e na tela de detalhes,
        via `_PartialGamificacao`) com `aria-live="polite"` e link "Ver meta" para a tela de detalhes.

---

## Histórico — Relatório "Movimentos por período" (concluído)

> Relatório de **extrato** que lista os movimentos bancários do período, com filtro por intervalo de datas e
> por múltiplas contas (checkboxes "Todas/Nenhuma"), inspirado no relatório `EvolucaoSaldoPeriodo` e na tela
> `MovimentoBancario/Index`. Lista **todos** os movimentos não deletados (não respeita `IgnorarMovimentacoes`).

- [x] **Fase D (Definição)** Modelo `MovimentoBancarioPeriodo` (+ `MovimentoBancarioPeriodoItem`) com datas,
      totais (Entradas/Saídas/Saldo líquido) e a lista de itens.
- [x] **Fase M (Modelo)** `RelatorioRepositorio.GetMovimentoBancarioPeriodo` sobre `MovimentosBancarios`
      (filtro por `OrganizacaoId`, `!Deletado`, intervalo de `DataMovimento`, contas opcionais) com Includes de
      ContaBancaria/Categoria(+CategoriaPai)/CentroClassificacao/Pessoa e ordenação por data/conta.
- [x] **Fase S/A (Serviço/API)** Endpoint `GET /api/Relatorio/movimento-bancario-periodo`
      (`dataInicial`, `dataFinal`, `contaBancariaId`, `txtContasBancariasIds`) no `RelatorioController` do AppServer.
- [x] **Fase R (Refit)** `IRelatorioRefit.MovimentoBancarioPeriodo(...)` e action `RelatorioController` no
      AppCliente (default = mês atual; `string.Join(',', contas)` para múltiplas contas; vazio = todas).
- [x] **Fase V (Views)** `MovimentoBancarioPeriodo.cshtml` (filtros + KPIs de Entradas/Saídas/Saldo líquido +
      tabela detalhada + botões Imprimir/CSV/HTML), ViewModels espelhados e `movimento-bancario-periodo.js`
      (multi-select genérico `mcMultiSelect`, impressão, CSV e HTML standalone — tudo CSP-safe). Item no
      `_MenuLateral` ("Movimentos por período").
- [x] **Fase E** Build da solução (0 erros).
- [x] **Ajuste** Saldo Inicial/Saldo Final do período (`SaldoInicial`/`SaldoFinal` no modelo/ViewModel) com a
      mesma lógica do `EvolucaoSaldoPeriodo` (reuso de `GetEvolucaoSaldoPeriodo`), exibidos em cards, no `tfoot`
      e nas exportações CSV/HTML.
