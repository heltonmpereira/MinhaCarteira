using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MinhaCarteira.Teste.AppCliente.Base;
using MinhaCarteira.Teste.AppCliente.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Testes;

/// <summary>
/// CRUD completo do Centro de Classificação executado inteiramente pelo AppCliente
/// (MVC → Refit → API), sem chamar a API diretamente.
/// </summary>
[Collection("E2E.CrudCentroClassificacao")]
public class CrudCentroClassificacaoTest(TestFixtureAppCliente fixture)
{
    [Fact]
    public async Task DeveExecutarCrudCompletoDeCentroClassificacaoPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var nome = $"Centro {sufixo}";
        var nomeAlterado = $"Centro {sufixo} alt";

        // ---------- Criar ----------
        var incluir = await web.IncluirAsync("CentroClassificacao", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["EhReceita"] = "true",
            ["EhDespesa"] = "true"
        });
        Assert.Equal(HttpStatusCode.Redirect, incluir.StatusCode);

        // ---------- Listar ----------
        var item = Assert.Single(await web.ObterTodosAsync("CentroClassificacao", nome));
        Assert.Contains(nome, item.Label);

        // ---------- Detalhes ----------
        var cancelattionToken = new CancellationToken();
        var detalhes = await web.GetAsync($"/CentroClassificacao/Detalhes/{item.Val}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);
        Assert.Contains(nome, await detalhes.Content.ReadAsStringAsync(cancelattionToken));

        // ---------- Alterar ----------
        var alterar = await web.AlterarAsync("CentroClassificacao", item.Val, new Dictionary<string, string>
        {
            ["Nome"] = nomeAlterado,
            ["EhReceita"] = "true",
            ["EhDespesa"] = "false"
        });
        Assert.Equal(HttpStatusCode.Redirect, alterar.StatusCode);

        var alterado = await web.ObterPorNomeAsync("CentroClassificacao", nomeAlterado);
        Assert.NotNull(alterado);
        Assert.Equal(item.Val, alterado!.Val);

        // ---------- Deletar ----------
        var deletar = await web.DeletarAsync("CentroClassificacao", item.Val);
        Assert.Equal(HttpStatusCode.Redirect, deletar.StatusCode);

        Assert.Null(await web.ObterPorNomeAsync("CentroClassificacao", nomeAlterado));
    }
}
