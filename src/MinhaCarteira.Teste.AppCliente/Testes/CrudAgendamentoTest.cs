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
/// CRUD do Agendamento e operações sobre suas parcelas (pagar, restaurar condição, alterar,
/// conciliar e estender), exercitados pelo fluxo real do AppCliente.
/// </summary>
[Collection("E2E.CrudAgendamento")]
public class CrudAgendamentoTest(TestFixtureAppCliente fixture)
{
    private static Dictionary<string, string> CamposIncluir(string descricao, Guid categoria, Guid centro, Guid conta)
        => new()
        {
            ["Descricao"] = descricao,
            ["Tipo"] = "Debito",
            ["DataInicial"] = DateTime.Today.ToString("yyyy-MM-dd"),
            ["Valor"] = "100",
            ["QuantidadeParcelas"] = "1",
            ["Intervalo"] = "1",
            ["TipoParcelas"] = "Unica",
            ["TipoRecorrencia"] = "Mensal",
            ["CategoriaId"] = categoria.ToString(),
            ["CentroClassificacaoId"] = centro.ToString(),
            ["ContaBancariaId"] = conta.ToString()
        };

    [Fact]
    public async Task DeveExecutarCrudCompletoDeAgendamentoPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var centro = await web.CriarCentroClassificacaoAsync($"Centro Ag {sufixo}");
        var categoria = await web.CriarCategoriaAsync($"Categoria Ag {sufixo}");
        var conta = await web.CriarContaBancariaAsync($"Conta Ag {sufixo}");

        var descricao = $"Agendamento {sufixo}";
        var descricaoAlterada = $"Agendamento {sufixo} alt";

        // ---------- Criar ----------
        var incluir = await web.IncluirAsync("Agendamento", CamposIncluir(descricao, categoria, centro, conta));
        Assert.Equal(HttpStatusCode.Redirect, incluir.StatusCode);

        // ---------- Listar ----------
        var item = Assert.Single(await web.ObterTodosAsync("Agendamento", descricao));
        Assert.Contains(descricao, item.Label);

        // ---------- Detalhes ----------
        var cancelattionToken = new CancellationToken();
        var detalhes = await web.GetAsync($"/Agendamento/Detalhes/{item.Val}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);
        Assert.Contains(descricao, await detalhes.Content.ReadAsStringAsync(cancelattionToken));

        // ---------- Alterar ----------
        // O agendamento não possui tela própria de edição (a manutenção ocorre nas parcelas);
        // o POST de alteração é exercitado reutilizando o token antiforgery da tela de Incluir.
        var camposAlterar = CamposIncluir(descricaoAlterada, categoria, centro, conta);
        camposAlterar["Id"] = item.Val.ToString();

        var alterar = await web.PostFormAsync("/Agendamento/Incluir", "/Agendamento/Alterar", camposAlterar);
        Assert.Equal(HttpStatusCode.Redirect, alterar.StatusCode);

        var alterado = await web.ObterPorNomeAsync("Agendamento", descricaoAlterada);
        Assert.NotNull(alterado);
        Assert.Equal(item.Val, alterado!.Val);

        // ---------- Deletar ----------
        // Excluir um agendamento remove as suas parcelas em aberto (o histórico do agendamento é mantido).
        var parcelasAntes = await web.ObterIdsPorAcaoAsync("/Agendamento/Index", "AlterarParcela");
        Assert.NotEmpty(parcelasAntes);

        var deletar = await web.DeletarAsync("Agendamento", item.Val);
        Assert.Equal(HttpStatusCode.Redirect, deletar.StatusCode);

        var parcelasDepois = await web.ObterIdsPorAcaoAsync("/Agendamento/Index", "AlterarParcela");
        Assert.Empty(parcelasDepois);
    }

    [Fact]
    public async Task DeveOperarParcelasDoAgendamentoPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var centro = await web.CriarCentroClassificacaoAsync($"Centro Par {sufixo}");
        var categoria = await web.CriarCategoriaAsync($"Categoria Par {sufixo}");
        var pessoa = await web.CriarPessoaAsync($"Pessoa Par {sufixo}");
        var conta = await web.CriarContaBancariaAsync($"Conta Par {sufixo}");

        var descricao = $"Agendamento Par {sufixo}";
        var agendamentoId = await web.CriarAgendamentoAsync(descricao, categoria, centro, conta);
        var hoje = DateTime.Today.ToString("yyyy-MM-dd");

        var parcelas = await web.ObterIdsPorAcaoAsync("/Agendamento/Index", "AlterarParcela");
        var parcelaId = Assert.Single(parcelas);

        // ---------- Pagar parcela ----------
        var pagar = await web.PostFormAsync(
            $"/Agendamento/PagarParcela/{parcelaId}",
            "/Agendamento/PagarParcela",
            new Dictionary<string, string>
            {
                ["Id"] = parcelaId.ToString(),
                ["AgendamentoId"] = agendamentoId.ToString(),
                ["Agendamento.Id"] = agendamentoId.ToString(),
                ["Agendamento.Tipo"] = "Debito",
                ["Data"] = hoje,
                ["Valor"] = "100",
                ["DataPagamento"] = hoje,
                ["ValorPago"] = "100"
            });
        Assert.Equal(HttpStatusCode.Redirect, pagar.StatusCode);

        // ---------- Restaurar condição da parcela ----------
        var restaurar = await web.PostFormAsync(
            $"/Agendamento/RestaurarCondicaoParcela/{parcelaId}",
            "/Agendamento/RestaurarCondicaoParcela",
            new Dictionary<string, string> { ["Id"] = parcelaId.ToString() });
        Assert.Equal(HttpStatusCode.Redirect, restaurar.StatusCode);

        // ---------- Tela de conciliação da parcela ----------
        var conciliar = await web.GetAsync($"/Agendamento/ConciliarParcela/{parcelaId}");
        Assert.Equal(HttpStatusCode.OK, conciliar.StatusCode);

        // ---------- Alterar parcela ----------
        var alterarParcela = await web.PostFormAsync(
            $"/Agendamento/AlterarParcela/{parcelaId}",
            "/Agendamento/AlterarParcela",
            new Dictionary<string, string>
            {
                ["Id"] = parcelaId.ToString(),
                ["AgendamentoId"] = agendamentoId.ToString(),
                ["Agendamento.Tipo"] = "Debito",
                ["Agendamento.TipoParcelas"] = "Unica",
                ["Agendamento.TipoRecorrencia"] = "Mensal",
                ["Agendamento.Intervalo"] = "1",
                ["NumeroParcela"] = "1",
                ["Data"] = hoje,
                ["Valor"] = "120",
                ["Agendamento.Descricao"] = descricao,
                ["ContaBancariaId"] = conta.ToString(),
                ["PessoaId"] = pessoa.ToString(),
                ["Agendamento.CategoriaId"] = categoria.ToString(),
                ["Agendamento.CentroClassificacaoId"] = centro.ToString(),
                ["AlterarAPenasEstaParcela"] = "true"
            });
        Assert.Equal(HttpStatusCode.Redirect, alterarParcela.StatusCode);

        // ---------- Estender parcelas por 5 anos ----------
        var estender = await web.GetAsync($"/Agendamento/EstenderParcelasPor5Anos/{agendamentoId}");
        Assert.Equal(HttpStatusCode.Redirect, estender.StatusCode);

        // ---------- Deletar parcela ----------
        var deletarParcela = await web.PostFormAsync(
            $"/Agendamento/DeletarParcela/{parcelaId}",
            "/Agendamento/DeletarParcela",
            new Dictionary<string, string> { ["Id"] = parcelaId.ToString() });
        Assert.Equal(HttpStatusCode.Redirect, deletarParcela.StatusCode);
    }
}
