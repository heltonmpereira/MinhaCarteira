using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MinhaCarteira.Teste.AppCliente.Base;
using MinhaCarteira.Teste.AppCliente.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Testes;

/// <summary>
/// CRUD completo da Categoria executa o fluxo real pelo AppCliente; o rótulo exibido nas
/// consultas (<c>ObterTodos</c>) é o <c>Caminho</c> da categoria, recalculado pelo gatilho do modelo.
/// </summary>
[Collection("E2E.CrudCategoriaPessoal")]
public class CrudCategoriaPessoalTest(TestFixtureAppCliente fixture)
{
    [Fact]
    public async Task DeveExecutarCrudCompletoDeCategoriaPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var nome = $"Categoria {sufixo}";
        var nomeAlterado = $"Categoria {sufixo} alt";

        // ---------- Criar ----------
        var incluir = await web.IncluirAsync("CategoriaPessoal", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["Icone.Nome"] = string.Empty
        });
        Assert.Equal(HttpStatusCode.Redirect, incluir.StatusCode);

        // ---------- Listar ----------
        var item = Assert.Single(await web.ObterTodosAsync("CategoriaPessoal", nome));
        Assert.Contains(nome, item.Label);

        // ---------- Detalhes ----------
        var cancelattionToken = new CancellationToken();
        var detalhes = await web.GetAsync($"/CategoriaPessoal/Detalhes/{item.Val}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);
        Assert.Contains(nome, await detalhes.Content.ReadAsStringAsync(cancelattionToken));

        // ---------- Alterar ----------
        var alterar = await web.AlterarAsync("CategoriaPessoal", item.Val, new Dictionary<string, string>
        {
            ["Nome"] = nomeAlterado,
            ["Icone.Nome"] = string.Empty
        });
        Assert.Equal(HttpStatusCode.Redirect, alterar.StatusCode);

        var alterado = await web.ObterPorNomeAsync("CategoriaPessoal", nomeAlterado);
        Assert.NotNull(alterado);
        Assert.Equal(item.Val, alterado!.Val);

        // ---------- Deletar ----------
        var deletar = await web.DeletarAsync("CategoriaPessoal", item.Val);
        Assert.Equal(HttpStatusCode.Redirect, deletar.StatusCode);

        Assert.Null(await web.ObterPorNomeAsync("CategoriaPessoal", nomeAlterado));
    }
}
