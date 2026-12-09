using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MinhaCarteira.Teste.AppCliente.Base;
using MinhaCarteira.Teste.AppCliente.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Testes;

/// <summary>
/// CRUD da Conta Bancária e suas ações específicas (prioridade, reordenação, atualização de saldos
/// e reativação) exercitados pelo AppCliente.
/// </summary>
[Collection("E2E.CrudContaBancaria")]
public class CrudContaBancariaTest(TestFixtureAppCliente fixture)
{
    private static readonly Guid Itau = FabricaEntidadesTeste.InstituicaoFinanceiraItau;

    [Fact]
    public async Task DeveExecutarCrudCompletoDeContaBancariaPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var nome = $"Conta {sufixo}";
        var nomeAlterado = $"Conta {sufixo} alt";

        // ---------- Criar ----------
        var incluir = await web.IncluirAsync("ContaBancaria", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["InstituicaoFinanceiraId"] = Itau.ToString(),
            ["DataSaldoInicial"] = DateTime.Today.ToString("yyyy-MM-dd"),
            ["ValorSaldoInicial"] = "0"
        });
        Assert.Equal(HttpStatusCode.Redirect, incluir.StatusCode);

        // ---------- Listar ----------
        var item = Assert.Single(await web.ObterTodosAsync("ContaBancaria", nome));
        Assert.Contains(nome, item.Label);

        // ---------- Detalhes ----------
        var detalhes = await web.GetAsync($"/ContaBancaria/Detalhes/{item.Val}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);

        // ---------- Alterar ----------
        var alterar = await web.AlterarAsync("ContaBancaria", item.Val, new Dictionary<string, string>
        {
            ["Nome"] = nomeAlterado,
            ["InstituicaoFinanceiraId"] = Itau.ToString(),
            ["DataSaldoInicial"] = DateTime.Today.ToString("yyyy-MM-dd"),
            ["ValorSaldoInicial"] = "10"
        });
        Assert.Equal(HttpStatusCode.Redirect, alterar.StatusCode);

        var alterado = await web.ObterPorNomeAsync("ContaBancaria", nomeAlterado);
        Assert.NotNull(alterado);
        Assert.Equal(item.Val, alterado!.Val);

        // ---------- Deletar ----------
        var deletar = await web.DeletarAsync("ContaBancaria", item.Val);
        Assert.Equal(HttpStatusCode.Redirect, deletar.StatusCode);
    }

    [Fact]
    public async Task DeveExecutarAcoesEspecificasDeContaBancariaPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var conta1 = await web.CriarContaBancariaAsync($"Conta A {sufixo}");
        var conta2 = await web.CriarContaBancariaAsync($"Conta B {sufixo}");

        // Vincula uma parcela de agendamento à conta1 para que a exclusão seja lógica
        // (contas com movimentos/parcelas são apenas marcadas como deletadas e podem ser reativadas).
        var centro = await web.CriarCentroClassificacaoAsync($"Centro Conta {sufixo}");
        var categoria = await web.CriarCategoriaAsync($"Categoria Conta {sufixo}");
        await web.CriarAgendamentoAsync($"Agendamento Conta {sufixo}", categoria, centro, conta1);

        // ---------- Prioridade ----------
        var incrementar = await web.GetAsync($"/ContaBancaria/IncrementarPrioridade?id={conta1}");
        Assert.Equal(HttpStatusCode.Redirect, incrementar.StatusCode);

        var decrementar = await web.GetAsync($"/ContaBancaria/DecrementarPrioridade?id={conta1}");
        Assert.Equal(HttpStatusCode.Redirect, decrementar.StatusCode);

        // ---------- Atualizar saldos ----------
        var atualizarSaldos = await web.GetAsync("/ContaBancaria/AtualizarSaldos");
        Assert.Equal(HttpStatusCode.Redirect, atualizarSaldos.StatusCode);

        // ---------- Reordenar (POST JSON, sem antiforgery) ----------
        var corpo = new StringContent(
            JsonSerializer.Serialize(new[] { conta2, conta1 }),
            Encoding.UTF8,
            "application/json");

        var cancelattionToken = new CancellationToken();
        var reordenar = await web.HttpClient.PostAsync("/ContaBancaria/Reordenar", corpo, cancelattionToken);
        Assert.Equal(HttpStatusCode.OK, reordenar.StatusCode);

        // ---------- Deletar + Reativar ----------
        var deletar = await web.DeletarAsync("ContaBancaria", conta1);
        Assert.Equal(HttpStatusCode.Redirect, deletar.StatusCode);

        var reativar = await web.GetAsync($"/ContaBancaria/Reativar?id={conta1}");
        Assert.Equal(HttpStatusCode.Redirect, reativar.StatusCode);
    }
}
