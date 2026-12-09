using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MinhaCarteira.Teste.AppCliente.Base;
using MinhaCarteira.Teste.AppCliente.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Testes;

/// <summary>
/// CRUD do Sonho (meta/plano) e operações do cofrinho (aportar e remover aporte),
/// executados inteiramente pelo AppCliente.
/// </summary>
[Collection("TestesE2EAppCliente")]
public class CrudSonhoTest(TestFixtureAppCliente fixture)
{
    [Fact]
    public async Task DeveExecutarCrudCompletoDeSonhoPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var nome = $"Sonho {sufixo}";
        var nomeAlterado = $"Sonho {sufixo} alt";

        // ---------- Criar ----------
        var incluir = await web.IncluirAsync("Sonho", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["ValorAlvo"] = "1000"
        });
        Assert.Equal(HttpStatusCode.Redirect, incluir.StatusCode);

        // ---------- Listar ----------
        var item = Assert.Single(await web.ObterTodosAsync("Sonho", nome));
        Assert.Contains(nome, item.Label);

        // ---------- Detalhes ----------
        var cancelattionToken = new CancellationToken();
        var detalhes = await web.GetAsync($"/Sonho/Detalhes/{item.Val}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);
        Assert.Contains(nome, await     detalhes.Content.ReadAsStringAsync(cancelattionToken));

        // ---------- Alterar ----------
        var alterar = await web.AlterarAsync("Sonho", item.Val, new Dictionary<string, string>
        {
            ["Nome"] = nomeAlterado,
            ["ValorAlvo"] = "2000"
        });
        Assert.Equal(HttpStatusCode.Redirect, alterar.StatusCode);

        var alterado = await web.ObterPorNomeAsync("Sonho", nomeAlterado);
        Assert.NotNull(alterado);
        Assert.Equal(item.Val, alterado!.Val);

        // ---------- Deletar ----------
        var deletar = await web.DeletarAsync("Sonho", item.Val);
        Assert.Equal(HttpStatusCode.Redirect, deletar.StatusCode);

        Assert.Null(await web.ObterPorNomeAsync("Sonho", nomeAlterado));
    }

    [Fact]
    public async Task DeveAportarERemoverAporteDoSonhoPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var sonhoId = await web.CriarSonhoAsync($"Sonho Aporte {sufixo}", 1000m);
        var urlDetalhes = $"/Sonho/Detalhes/{sonhoId}";
        const string observacao = "Aporte E2E";

        // ---------- Aportar ----------
        var aportar = await web.PostFormAsync(
            urlDetalhes,
            "/Sonho/Aportar",
            new Dictionary<string, string>
            {
                ["SonhoId"] = sonhoId.ToString(),
                ["Valor"] = "250",
                ["Data"] = DateTime.Today.ToString("yyyy-MM-dd"),
                ["Observacao"] = observacao
            });
        Assert.Equal(HttpStatusCode.Redirect, aportar.StatusCode);

        var htmlComAporte = await web.ObterHtmlAsync(urlDetalhes);
        Assert.Contains(observacao, htmlComAporte);

        // ---------- Remover aporte ----------
        var aporteId = await web.ObterIdCampoOcultoAsync(urlDetalhes, "id");

        var remover = await web.PostFormAsync(
            urlDetalhes,
            "/Sonho/RemoverAporte",
            new Dictionary<string, string>
            {
                ["id"] = aporteId.ToString(),
                ["sonhoId"] = sonhoId.ToString()
            });
        Assert.Equal(HttpStatusCode.Redirect, remover.StatusCode);

        var htmlSemAporte = await web.ObterHtmlAsync(urlDetalhes);
        Assert.DoesNotContain(observacao, htmlSemAporte);
    }
}
