using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MinhaCarteira.Teste.AppCliente.Base;
using MinhaCarteira.Teste.AppCliente.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Testes;

/// <summary>
/// CRUD do Monitor de Dashboard pelo AppCliente. O monitor depende de um Agendamento real
/// (chave estrangeira), criado previamente pela própria fábrica de entidades de teste.
/// </summary>
[Collection("E2E.CrudDashboardMonitor")]
public class CrudDashboardMonitorTest(TestFixtureAppCliente fixture)
{
    [Fact]
    public async Task DeveExecutarCrudCompletoDeDashboardMonitorPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var centro = await web.CriarCentroClassificacaoAsync($"Centro Mon {sufixo}");
        var categoria = await web.CriarCategoriaAsync($"Categoria Mon {sufixo}");
        var conta = await web.CriarContaBancariaAsync($"Conta Mon {sufixo}");
        var agendamento = await web.CriarAgendamentoAsync($"Agendamento Mon {sufixo}", categoria, centro, conta);

        var titulo = $"Monitor {sufixo}";
        var tituloAlterado = $"Monitor {sufixo} alt";

        // ---------- Criar ----------
        var incluir = await web.IncluirAsync("DashboardMonitor", new Dictionary<string, string>
        {
            ["Titulo"] = titulo,
            ["CorFundo"] = "bg-gradient-info",
            ["CriterioBuscaMovimentosJson"] = "[]",
            ["AgendamentoId"] = agendamento.ToString()
        });
        Assert.Equal(HttpStatusCode.Redirect, incluir.StatusCode);

        // ---------- Listar ----------
        var item = await web.ObterIdUnicoNaListagemAsync("/DashboardMonitor/Index");

        // ---------- Detalhes ----------
        var cancelattionToken = new CancellationToken();
        var detalhes = await web.GetAsync($"/DashboardMonitor/Detalhes/{item}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);
        Assert.Contains(titulo, await detalhes.Content.ReadAsStringAsync(cancelattionToken));

        // ---------- Alterar ----------
        var alterar = await web.AlterarAsync("DashboardMonitor", item, new Dictionary<string, string>
        {
            ["Titulo"] = tituloAlterado,
            ["CorFundo"] = "bg-gradient-info",
            ["CriterioBuscaMovimentosJson"] = "[]",
            ["AgendamentoId"] = agendamento.ToString()
        });
        Assert.Equal(HttpStatusCode.Redirect, alterar.StatusCode);

        var htmlAlterado = await web.ObterHtmlAsync($"/DashboardMonitor/Detalhes/{item}");
        Assert.Contains(tituloAlterado, htmlAlterado);

        // ---------- Deletar ----------
        var deletar = await web.DeletarAsync("DashboardMonitor", item);
        Assert.Equal(HttpStatusCode.Redirect, deletar.StatusCode);

        var ids = await web.ObterIdsNaListagemAsync("/DashboardMonitor/Index");
        Assert.DoesNotContain(item, ids);
    }
}
