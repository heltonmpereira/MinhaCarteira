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
/// Prova o ciclo CRUD completo (Incluir, Listar, Detalhes, Alterar, Deletar) de uma entidade
/// executado inteiramente pela camada cliente (MVC + Refit), sem chamar a API diretamente.
/// </summary>
[Collection("TestesE2EAppCliente")]
public class CrudPessoaTest(TestFixtureAppCliente fixture)
{
    [Fact]
    public async Task DeveExecutarCrudCompletoDePessoaPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var nome = $"Pessoa E2E {Guid.NewGuid().ToString("N")[..6]}";
        var nomeAlterado = nome + " (alterada)";

        // ---------- Criar ----------
        var respostaIncluir = await web.PostFormAsync(
            "/Pessoa/Incluir",
            "/Pessoa/Incluir",
            new Dictionary<string, string>
            {
                ["Nome"] = nome,
                ["EhCliente"] = "true"
            });

        Assert.Equal(HttpStatusCode.Redirect, respostaIncluir.StatusCode);

        // ---------- Listar ----------
        var itens = await web.ObterTodosAsync("Pessoa", nome);
        var item = Assert.Single(itens);
        Assert.Contains(nome, item.Label);

        // ---------- Detalhes ----------
        var cancelattionToken = new CancellationToken();
        var detalhes = await web.GetAsync($"/Pessoa/Detalhes/{item.Val}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);
        Assert.Contains(nome, await detalhes.Content.ReadAsStringAsync(cancelattionToken));

        // ---------- Alterar ----------
        var respostaAlterar = await web.PostFormAsync(
            $"/Pessoa/Alterar/{item.Val}",
            "/Pessoa/Alterar",
            new Dictionary<string, string>
            {
                ["Id"] = item.Val.ToString(),
                ["Nome"] = nomeAlterado,
                ["EhCliente"] = "true"
            });

        Assert.Equal(HttpStatusCode.Redirect, respostaAlterar.StatusCode);

        var itemAlterado = await web.ObterPorNomeAsync("Pessoa", nomeAlterado);
        Assert.NotNull(itemAlterado);
        Assert.Equal(item.Val, itemAlterado.Val);

        // ---------- Deletar ----------
        var respostaDeletar = await web.PostFormAsync(
            $"/Pessoa/Deletar/{item.Val}",
            "/Pessoa/Deletar",
            new Dictionary<string, string>
            {
                ["Id"] = item.Val.ToString()
            });

        Assert.Equal(HttpStatusCode.Redirect, respostaDeletar.StatusCode);

        var aposDeletar = await web.ObterPorNomeAsync("Pessoa", nomeAlterado);
        Assert.Null(aposDeletar);
    }
}
