# TODO

## Swagger ativo em produção, porém protegido por usuário e senha (HTTP Basic)

Objetivo: manter o Swagger **habilitado em produção**, mas exigir **usuário e senha** antes de acessar
`/swagger` e `/swagger/v1/swagger.json`. Em desenvolvimento continua livre.

Contexto: isto **substitui** o passo 1 do item D5 (que apenas escondia o Swagger em produção).

### Passos

- [ ] **1. `using`s no topo de `MinhaCarteira.AppServer/Startup.cs`**
  ```csharp
  using System;
  using System.Security.Cryptography;
  using System.Text;
  ```

- [ ] **2. Em `Startup.Configure`, trocar o bloco do Swagger por este:**
  ```csharp
  var swaggerUsuario = Configuration["Swagger:Usuario"];
  var swaggerSenha = Configuration["Swagger:Senha"];
  var swaggerProtegido = !string.IsNullOrWhiteSpace(swaggerUsuario);

  // Em Development: Swagger livre. Em Production: só liga se houver credenciais.
  if (!env.IsProduction() || swaggerProtegido)
  {
      if (swaggerProtegido)
      {
          app.Use(async (context, next) =>
          {
              if (!context.Request.Path.StartsWithSegments("/swagger"))
              {
                  await next();
                  return;
              }

              var cabecalho = context.Request.Headers.Authorization.ToString();

              if (cabecalho.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
              {
                  try
                  {
                      var decodificado = Encoding.UTF8.GetString(
                          Convert.FromBase64String(cabecalho["Basic ".Length..]));
                      var partes = decodificado.Split(':', 2);

                      if (partes.Length == 2 &&
                          CryptographicOperations.FixedTimeEquals(
                              Encoding.UTF8.GetBytes(partes[0]), Encoding.UTF8.GetBytes(swaggerUsuario)) &&
                          CryptographicOperations.FixedTimeEquals(
                              Encoding.UTF8.GetBytes(partes[1]), Encoding.UTF8.GetBytes(swaggerSenha ?? string.Empty)))
                      {
                          await next();
                          return;
                      }
                  }
                  catch (FormatException)
                  {
                      // header Base64 inválido/ausente → cai no 401 abaixo
                  }
              }

              context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger\", charset=\"UTF-8\"";
              context.Response.StatusCode = StatusCodes.Status401Unauthorized;
          });
      }

      app.UseSwagger();
      app.UseSwaggerUI(c =>
      {
          c.SwaggerEndpoint(
              $"{Configuration["UrlBase"]}{Configuration["SwaggerEndpoint"]}",
              "MinhaCarteira - API v1");
          c.InjectStylesheet($"{Configuration["UrlBase"]}/css/SwaggerDark.css");
          c.DocExpansion(DocExpansion.None);
      });
  }
  ```

- [ ] **3. Credenciais via secrets (não versionar em `appsettings.json`)**
  - Local (user-secrets):
    ```
    dotnet user-secrets set "Swagger:Usuario" "swagger"
    dotnet user-secrets set "Swagger:Senha" "umaSenhaForte"
    ```
  - Produção (variáveis de ambiente):
    ```
    Swagger__Usuario=swagger
    Swagger__Senha=umaSenhaForte
    ```

### Comportamento esperado

- **Development**: `/swagger` abre direto (sem senha).
- **Production com `Swagger:Usuario`/`Senha` definidos**: o navegador exibe o prompt nativo de usuário/senha
  ao acessar `/swagger` (e o mesmo vale para `/swagger/v1/swagger.json`).
- **Production sem credenciais**: Swagger **não** é exposto (404).
- O "Try it out" continua funcionando: o JWT da API é informado à parte pelo botão **Authorize** (scheme `bearer`).
- http Basic transmite `usuario:senha` em Base64 (não é criptografia) → usar somente sob HTTPS (já garantido por
  `UseHttpsRedirection`/HSTS).

### Notas

- A comparação usa `CryptographicOperations.FixedTimeEquals` para evitar *timing attack*; tamanhos diferentes
  retornam `false` sem lançar exceção.
- Alternativa de organização: extrair o `app.Use(...)` para uma classe
  `SwaggerBasicAuthMiddleware` em `MinhaCarteira.AppServer/Helper/` e registrar com
  `app.UseMiddleware<...>()` (mais testável, porém cria um arquivo novo).
- Endurecimento opcional: guardar um **hash** da senha (ex.: PBKDF2) em `Swagger:SenhaHash` e comparar o hash,
  em vez do texto plano.

---

## Bloco D — Segurança crítica (itens já aplicados)

- [x] **D1.** Backup do token do admin (`__jwtApiOrig`) + `AcessarComoComToken` para o "Sair do Acesso como".
- [x] **D2.** Impersonação restrita a `superadmin,admin` (e correção do `"super,admin"`).
- [x] **D3.** Filtro por organização logada (`FiltrarPorOrganizacaoLogada`) no `PadraoApiController`.
- [x] **D4.** Validação de posse generalizada (`IdValidacaoPosse` / `IgnorarValidacaoPosse`).
- [ ] **D5.** Swagger/CORS por ambiente → ver seção "Swagger ativo em produção..." acima (substitui o passo 1).

---

## Bloco E — Bugfix

Formato de trabalho: **um item por vez + guia manual** (o assistente não implementa; apenas detalha o passo a passo).

### P0 — Crítico

- [x] **E1. "Sair do Acesso como" quebra quando faltam cookies**
  - `MinhaCarteira.AppCliente/Controllers/LoginController.cs` (L214-219)
  - Guard `if (IsNullOrWhiteSpace(id) || IsNullOrWhiteSpace(token))` executa `Logout()` **sem `return`** →
    segue para `new Guid(idUsuarioLogado)` com valor nulo e estoura.
  - Correção: adicionar `return RedirecionarPaginaInicialSite();` dentro do `if`.
  - **Aplicado**: bloco `if` com `return`; o `try/catch (ApiException)` foi removido — passou a ser tratado
    pelo handler global (`app.UseExceptionHandler("/Error")` + `ErrorController`/`ErrorViewModel`).

- [x] **E2. `ImportarNotificacao` marcado como `[AllowAnonymous]`** — *risco assumido*
  - `MinhaCarteira.AppServer/Controllers/ImportarArquivoController.cs` (L34-38)
  - Endpoint de importação de notificação bancária exposto sem autenticação.
  - **Decisão do usuário: manter como está (assumir o risco).** Justificativa: é consumido por integração
    externa sem JWT; a `ImportarArquivoServico` valida que a conta pertence ao `ProprietarioId` informado.
  - Risco remanescente: qualquer um com um par válido `ProprietarioId`+`ContaBancariaId` pode injetar
    movimentos falsos. Se um dia quiser fechar: exigir segredo em header (ex.: `X-Api-Key`) mantendo o
    `[AllowAnonymous]`, ou trocar por JWT (`[Authorize]`).

- [x] **E3. Auditoria e Log vazam dados de todas as organizações**
  - `MinhaCarteira.AppServer/Controllers/AuditoriaController.cs`
  - `MinhaCarteira.AppServer/Controllers/LogController.cs`
  - `[Authorize]` sem `Roles` e filtro de `OrganizacaoId` **comentado** → qualquer usuário autenticado lê tudo.
  - **Aplicado** em dois passos:
    1. `[Authorize(Roles = "superadmin,admin")]` + overrides de posse/org (`IgnorarValidacaoPosse`,
       `PropriedadeValidacaoPosse = "OrganizacaoId"`, `IdValidacaoPosse = IdOrganizacaoUsuarioLogado`,
       `FiltroRegistros = FiltrarPorOrganizacaoLogada`), como no `UsuarioController`.
    2. Refatoração para reuso: `PadraoApiController<TServico>` ficou só com a infraestrutura e foi criado
       `BaseLeituraApiController<TEntidade, TPK, TServico>` com `Navegar` + `ObterPorId` (leitura).
       `BaseApiController` e os controllers de Auditoria/Log herdam dele.
  - Efeitos colaterais corrigidos no caminho: `ObterPorId` do base estava com `<Log>` fixo (500 em todos os
    `GET api/{controller}/{id}`) e a validação de posse do `ObterPorId` tinha sido perdida.

### P1 — Alto

- [x] **E4. `ConfrontarUsuarioLogadoAttribute` roda após a action**
  - `MinhaCarteira.AppCliente/Filter/ConfrontarUsuarioLogadoAttribute.cs` (L9-27)
  - Validava em `OnResultExecuting` (pós-execução) em vez de `OnActionExecuting`; `routeValues` pode ser nulo.
  - **Aplicado**: validação movida para `OnActionExecuting` (bloqueia a action antes de executar) + null-check em
    `routeValues`. Usado em `MeuPerfil` (GET/POST) no `LoginController` (AppCliente).
  - **Verificado**: compilação `0 avisos / 0 erros`.

- [x] **E5. `BaseRepositorio.DeletarRange` faz hard delete** — *aceita (mantida como está)*
  - `MinhaCarteira.Modelo/Repositorio/Base/BaseRepositorio.cs` (L31-42)
  - Usa `Tabela.RemoveRange(objs)` (exclusão física) enquanto o restante do sistema usa soft delete (`Deletado`).
  - **Decisão do usuário**: manter o hard delete.

- [x] **E6. `ConfrontarUsuarioLogadoEProprietario` pode lançar NRE**
  - `MinhaCarteira.AppServer/Controllers/Base/PadraoApiController.cs` (L84-104)
  - Usa `resp.Dados.GetValue(...)` sem checar `resp?.Dados == null`.
  - **Aplicado (fail-closed)**: o cast passou a ser `if (retornoOk.Value is not IRespostaServico<TEntidade> resp || resp.Dados is null)
    return FalhaValidacaoUsuario();`. Verificado que o `ServicoHelper` devolve `BadRequest` quando `BemSucedido == false`,
    então o NRE não era reproduzível; ainda assim ficou fechado por segurança.

- [x] **E6.1. `LoginController` (API) — `ObterPorId` valida posse com a propriedade errada**
  - `MinhaCarteira.AppServer/Controllers/LoginController.cs` (`ObterPorId`, `[HttpGet("{id:guid}")]`)
  - Chamava `ConfrontarUsuarioLogadoEProprietario<Usuario>(resposta)` usando o default
    `PropriedadeValidacaoPosse = "ProprietarioId"`, mas `Usuario` só tem `OrganizacaoId` → a checagem era pulada
    → **qualquer usuário autenticado lia qualquer `Usuario` pelo `id`**, incluindo `PasswordHash` (IDOR).
  - **Aplicado**: overrides no `LoginController`
    `PropriedadeValidacaoPosse => "OrganizacaoId"` e `IdValidacaoPosse => IdOrganizacaoUsuarioLogado`.
  - **Decisão de design (centralização)**: `IgnorarValidacaoPosse` deixou de ser override por controller e passou a
    ter o **default no `PadraoApiController`** = `UsuarioEhSuperAdmin` (atribuído no construtor).
    Foram removidos os overrides redundantes de `AuditoriaController`, `LogController`, `UsuarioController` e
    `LoginController`. Comportamento idêntico ao anterior (superadmin global), com menos duplicação.
    Coerente com `ObterFiltroInicial`, que já ignora o filtro de organização para superadmin.
  - **Verificado**: compilação `0 avisos / 0 erros`.
  - Observação: alternativamente `protected virtual bool IgnorarValidacaoPosse => UsuarioEhSuperAdmin;`
    (expressão, igual aos demais virtuais) evitaria o "assign de virtual no construtor" — opcional.

- [x] **E7. `AtribuirItemAoUsuarioLogado` ignora `ProprietarioId` nullable**
  - `MinhaCarteira.AppServer/Controllers/Base/PadraoApiController.cs` (L64-77)
  - Só definia o dono quando a propriedade **não** é nullable → `Categoria`, `Arquivo` e `Icone`
    (`ProprietarioId` é `Guid?`) ficavam sem dono; com o filtro `FiltrarPorUsuarioLogadoOuSemUsuarioEspecificado`
    viravam registros "globais" visíveis a todos (qualquer usuário autenticado na API).
  - **Aplicado**: passa a atribuir o dono também para propriedades `Guid?`, **exceto** para `superadmin`/`admin`
    (que seguem podendo criar registros globais no fluxo da Area Admin). Substituído
    `item.SetValue("ProprietarioId", IdUsuarioLogado)` por `prop.SetValue(item, id)` tipado (`Guid.TryParse`),
    necessário para funcionar corretamente com `Guid?`.
  - **Verificado**: compilação `0 avisos / 0 erros`.

- [x] **E8. Endpoints sem validação de posse (IDOR)**
  - Implementado via `[ValidarPosse]` (`ValidarPosseAttribute` + `IValidacaoPosseController`).
  - `AgendamentoController` (parcelas), `ContaBancariaController`, `MovimentoBancarioController`.
  - **Regressões corrigidas**: `RestaurarCondicaoParcela` (`typeof(AgendamentoParcela)`),
    `ConciliarParcela` (`Id => ParcelaId` no request), `EstenderParcelasPor5Anos` (`[ValidarPosse]` default),
    `RemoverTransferenciaBancaria` (valida só o id do movimento).
  - `ValidarPosseAttribute`: coleções → todos os itens; objeto com `Id` → usa `Id`;
    senão o 1º argumento `Guid`/string-guid.
  - **Verificado**: compilação `0 avisos / 0 erros`.

### P2 — Médio

- [x] **E9. `TotalPaginas` gera página extra**
  - `MinhaCarteira.Servico/Servico/Base/BaseServico.cs` (L91-92)
  - `(total / itens) + 1` somava 1 quando a divisão era exata → página extra vazia.
  - **Aplicado**: `(int)Math.Ceiling(retorno.TotalRegistros / (double)retorno.ItensPorPagina)`.
  - Nota: `TotalPaginas` não é lido em nenhum lugar (o pager usa `X.PagedList.StaticPagedList`, que recalcula
    em `ListaBaseViewModel`); é correção latente. Com 0 registros o valor passa de 1 para 0 (sem consumidor).
  - **Verificado**: compilação `0 avisos / 0 erros`.

- [x] **E10. `_MenuLateral.cshtml` acessa `.Value` sem `?.`**
  - `MinhaCarteira.AppCliente/Views/Shared/_MenuLateral.cshtml` (L26, 33, 40, 65)
  - `FirstOrDefault(...).Value` → NRE quando a claim não existe.
  - **Aplicado**: `FirstOrDefault(...)?.Value` nos 4 pontos.
  - **Verificado**: compilação `0 avisos / 0 erros`.

- [x] **E11. `Guid.Parse` sem validação**
  - `MinhaCarteira.AppServer/Controllers/ImportarArquivoController.cs` (L21-31)
  - `Guid.Parse(IdUsuarioLogado)` estourava com entrada inválida (HTTP 500).
  - **Aplicado**: `if (!Guid.TryParse(IdUsuarioLogado, out var idProprietario)) return new FalhaValidacaoUsuarioResult();` (403).
  - **Verificado**: compilação `0 avisos / 0 erros`.

- [x] **E12. `NotImplementedException` após processar**
  - `MinhaCarteira.Servico/Servico/AgendamentoServico.cs` (L241-291)
  - `ConciliarParcelasAPartirDashboardMonitor` executava a lógica e sempre terminava lançando exceção (HTTP 500).
  - **Aplicado**: removido o `throw`; retorna `RespostaServico<bool>` com `Dados = houveConciliacao`
    (agrega `resultadoConciliacao.BemSucedido`, que antes era calculado e nunca usado). `BemSucedido = true`.
  - **Verificado**: compilação `0 avisos / 0 erros`.

- [x] **E13. Ordenação `"id"` em minúsculo** — *verificado, sem alteração*
  - `MinhaCarteira.Modelo/Repositorio/Base/BaseRepositorio.cs` (L87-103)
  - `criterio.Ordenacao = "id"` vs propriedade `Id`.
  - **Verificado**: `Dhani.Utilitarios.Helper.OrderByHelper.OrderBy(IQueryable<T>, string)` resolve o membro de
    forma **case-insensitive** — teste empírico com o pacote 2.0.1.1 (net46): `OrderBy("id")` ordenou por `Id` (`OK: 1,2`).
  - Sem alteração necessária.

- [x] **E14. `DateTime.Now` na expiração do token**
  - `MinhaCarteira.Servico/Servico/LoginServico.cs` (L117, L166)
  - **Aplicado**: `DateTime.UtcNow.AddMonths(1)` nas duas linhas (alinhado ao `IssuedAt = UtcNow` do `TokenServico`).
  - **Verificado (teste empírico)**: `EpochTime.GetIntDate(DateTime.Now) == GetIntDate(DateTime.UtcNow)` (pacote
    `System.IdentityModel.Tokens.Jwt 8.23.0`) → a lib já normalizava Local->UTC; **não era bug funcional**,
    apenas inconsistência. Alteração de robustez.
  - **Verificado**: compilação `0 avisos / 0 erros`.

### Descartados na varredura (não são bugs)

- Role `usuariologado` — é adicionada também no login normal (`LoginServico`).
- `Utils.Excluir` vs `Utils.SalvarAsync` — `Extensao` já vem com o ponto incluído.
- `"super,admin"` — já corrigido.
