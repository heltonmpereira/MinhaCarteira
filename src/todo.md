# TODO — Busca Global na Tela Inicial

> Backlog incremental da funcionalidade de **Busca Global** na `Index` do sistema MinhaCarteira.
> Marcar o progresso a cada tarefa concluída. Convenção: `[ ]` pendente · `[~]` em andamento · `[x]` concluído.

## Objetivo

Adicionar uma barra de pesquisa (com botão de lupa) na tela inicial que realiza busca global em **todos os módulos**
(agendamento, movimento, conta, pessoa, categoria, centro de classificação, monitor), pesquisando o texto digitado nos
campos de **observação** e **nome/título/descrição**. O resultado substitui os painéis atuais (ou é sobreposto por) uma
tabela **agrupada por módulo**, com botão de **"Ver detalhes"** que leva à tela de edição do item.

## Escopo dos módulos e campos pesquisados

| Módulo | Entidade | Campos pesquisados | Rota de edição (Ver detalhes) |
|---|---|---|---|
| Agendamento | `Agendamento` | `Descricao`, `Observacao` | `/Agendamento/Alterar/{id}` |
| Movimento | `MovimentoBancario` | `Descricao`, `Observacao` | `/MovimentoBancario/Alterar/{id}` |
| Conta | `ContaBancaria` | `Nome` | `/ContaBancaria/Alterar/{id}` |
| Pessoa | `Pessoa` | `Nome`, `NomeExtrato` | `/Pessoa/Alterar/{id}` |
| Categoria | `Categoria` | `Nome` | `/CategoriaPessoal/Alterar/{id}` |
| Centro de Classificação | `CentroClassificacao` | `Nome` | `/CentroClassificacao/Alterar/{id}` |
| Monitor | `DashboardMonitor` | `Titulo` | `/DashboardMonitor/Alterar/{id}` |

## Arquitetura (fluxo da chamada)

```
Index.cshtml (barra + lupa + JS)
   └─> AppCliente/HomeController.PartialResultadoBusca(termo)
         └─> IHomeRefit.BuscarGlobal(termo)        [Refit]
               └─> AppServer/HomeController.BuscarGlobal(termo)   [HttpPost /buscar-global]
                     └─> IHomeServico.BuscarGlobal(termo)
                           └─> HomeServico  (agrega Navegar() de cada módulo, filtrando por proprietário)
```

---

## Fase 0 — Preparação

- [x] **T0.1** Confirmar com o usuário o plano de escopo (arquivos, impactos) antes de iniciar a implementação.
      → Aprovado. Modo: guia + trechos de código. Exibição: sobrepor (ocultar painéis) com botão "Limpar".

## Fase 1 — Camada de Definição (contratos e modelos)

- [x] **T1.1** Criar modelo de retorno `ItemBuscaGlobal` em `MinhaCarteira.Definicao\Modelo\`
      (campos: `Modulo`, `Id`, `Titulo`, `Descricao`, `Controlador`, `Area`).
      → Ajustado para genérico: `ItemBuscaGlobal<TPK>` (Id é `TPK`).
- [x] **T1.2** Adicionar método `BuscaGlobal(string termo)` na interface `IHomeServico`
      em `MinhaCarteira.Definicao\Interface\Servico\IHomeServico.cs`.
      → Nome final adotado: `BuscaGlobal` (usar este nome nas demais camadas).

## Fase 2 — Camada de Serviço

- [x] **T2.1** Injetar `IPessoaServico`, `ICategoriaServico`, `ICentroClassificacaoServico` no construtor de
      `MinhaCarteira.Servico\Servico\HomeServico.cs`.
- [x] **T2.2** Implementar helper de critério: montar `FiltroBase` com `GrupoFiltro` (relação `Or`) contendo
      `FiltroOpcao` com `TipoOperadorBusca.Contem` para cada campo pesquisável do módulo.
- [x] **T2.3** Implementar `BuscaGlobal` agregando os resultados dos 7 módulos via `Navegar()`
      (respeitando o isolamento multi-tenant já aplicado em `BaseRepositorio`).
      → Refatorado com helper genérico `AdicionarResultados<T, TPK>`.

## Fase 3 — Endpoint na API (AppServer)

- [x] **T3.1** Adicionar `[HttpPost("buscar-global")]` `BuscaGlobal(string termo)` em
      `MinhaCarteira.AppServer\Controllers\HomeController.cs`, retornando `ToPagedResult()`.

## Fase 4 — Integração Refit (AppCliente)

- [x] **T4.1** Adicionar método `BuscaGlobal(string termo)` em `MinhaCarteira.AppCliente\Refit\IHomeRefit.cs`.

## Fase 5 — ViewModels do AppCliente

- [x] **T5.1** Criar `ItemBuscaGlobalViewModel` em `MinhaCarteira.AppCliente\ViewModel\`.
- [x] ~~**T5.2** Criar `ResultadoBuscaGlobalViewModel` (agrupamento por módulo).~~
      → **Dispensado**: agrupamento feito na própria View via `GroupBy(x => x.Modulo)`.

## Fase 6 — Controller do AppCliente

- [x] **T6.1** Adicionar action `PartialResultadoBusca(string termo)` em
      `MinhaCarteira.AppCliente\Controllers\HomeController.cs`, retornando `PartialView`.

## Fase 7 — Views

- [x] **T7.1** Criar partial `_PartialResultadoBuscaGlobal.cshtml` (tabela agrupada por módulo +
      botão "Ver detalhes").
- [x] **T7.2** Adicionar barra de pesquisa + botão de lupa na `Views\Home\Index.cshtml`.
- [x] **T7.3** Adicionar JS (com `nws-csp-add-nonce="true"`) para chamar a busca, exibir resultados e
      permitir limpar/voltar aos painéis originais.

## Fase 8 — Validação

- [x] **T8.1** Validar conformidade com CSP (sem `style` inline, scripts com nonce).
      → OK: partial e Index usam apenas classes Bootstrap; `<script nws-csp-add-nonce="true">` preservado.
- [x] **T8.2** Validar antiforgery (`XSRF-TOKEN`) na chamada AJAX.
      → OK: a busca usa **GET** (`.load(url + '?termo=...')`), não exige token antiforgery.
- [x] **T8.3** Compilar a solution e corrigir erros.
      → **Compilação com êxito — 0 erros** (avisos MSB3026 de cópia de DLL quando o app está rodando são inofensivos).
- [x] **T8.4** Teste manual: busca por texto em cada módulo e navegação ao item via "Ver detalhes".
      → Validado pelo usuário.
- [x] **T8.5** Teste manual: isolamento multi-tenant (usuário não vê dados de outro proprietário).
      → Validado pelo usuário.

## Fase 9 — Mover a busca global para a barra superior (navbar)

> Objetivo: mover o formulário de busca da `Index`/Home para a **navbar principal** (`_Layout.cshtml`),
> no grupo da direita (`navbar-nav ms-auto`), antes do ícone de tema. Comportamento em telas que não são a Home:
> **redirecionar para a Home** com `?termo=...` e a Home executa a busca ao carregar.

- [x] **T9.1** Adicionar o `<form id="formBuscaGlobal">` na navbar de `_Layout.cshtml`
      (grupo `ms-auto`, antes do tema; renderizar só para autenticados) + largura via bloco `<style>` (CSP).
- [x] **T9.2** Adicionar JS no `_Layout.cshtml` (com nonce) para o submit: redirecionar para `Home/Index?termo=...`.
- [x] **T9.3** Remover o `<form>` da `Index.cshtml` e ajustar o JS: repor `#divResultadoBusca`, remover o
      handler de submit e ler `?termo=` na carga para executar a busca.
- [x] **T9.4** Ajustar `limparBuscaGlobal` (limpar `#txtBuscaGlobal` e remover `?termo=` da URL).
- [x] **T9.5** Validar (CSP, compilação e teste manual de busca a partir de outra tela).
      → Compilação do `MinhaCarteira.AppCliente`: **0 erros / 0 avisos** (build completo só falha por
        lock de DLL do IIS Express — `MSB3021/MSB3027`, sem erros de código). Teste manual: OK pelo usuário.

## Pendências / Correções posteriores

- [x] **P1** Corrigir o `AdicionarResultados` de **Categoria** no `HomeServico` (`HomeServico.cs`).
      O `Controlador = nameof(Categoria)` = `"Categoria"` só resolve com `Area = "admin"`; para a rota
      pessoal usar `"CategoriaPessoal"` + `Area = ""`.
      → Decisão: **rota pessoal (`CategoriaPessoal`)**. Aplicado.
