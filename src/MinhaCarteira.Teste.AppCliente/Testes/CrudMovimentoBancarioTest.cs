using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using MinhaCarteira.Teste.AppCliente.Base;
using MinhaCarteira.Teste.AppCliente.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Testes;

/// <summary>
/// CRUD do Movimento Bancário e suas operações de Transferência e Conciliação (GET),
/// exercitados pelo fluxo real do AppCliente. Observação: o extrato é sempre consultado por
/// conta (<c>/MovimentoBancario/Index/{contaId}</c>), pois é assim que a tela funciona.
/// </summary>
[Collection("E2E.CrudMovimentoBancario")]
public class CrudMovimentoBancarioTest(TestFixtureAppCliente fixture)
{
    [Fact]
    public async Task DeveExecutarCrudCompletoDeMovimentoBancarioPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var centro = await web.CriarCentroClassificacaoAsync($"Centro Mov {sufixo}");
        var categoria = await web.CriarCategoriaAsync($"Categoria Mov {sufixo}");
        var pessoa = await web.CriarPessoaAsync($"Pessoa Mov {sufixo}");
        var conta = await web.CriarContaBancariaAsync($"Conta Mov {sufixo}");

        var hoje = DateTime.Today.ToString("yyyy-MM-dd");
        var competencia = DateTime.Today.ToString("yyyyMM");
        var descricao = $"Movimento {sufixo}";
        var descricaoAlterada = $"Movimento {sufixo} alt";

        var camposBase = new Dictionary<string, string>
        {
            ["TipoMovimento"] = "Debito",
            ["DataMovimento"] = hoje,
            ["Competencia"] = competencia,
            ["Valor"] = "50",
            ["PessoaId"] = pessoa.ToString(),
            ["CategoriaId"] = categoria.ToString(),
            ["CentroClassificacaoId"] = centro.ToString(),
            ["ContaBancariaId"] = conta.ToString()
        };

        // ---------- Criar ----------
        var camposIncluir = new Dictionary<string, string>(camposBase) { ["Descricao"] = descricao };
        var incluir = await web.IncluirAsync(
            "MovimentoBancario",
            camposIncluir,
            $"/MovimentoBancario/Incluir?idContaBancaria={conta}");
        Assert.Equal(HttpStatusCode.Redirect, incluir.StatusCode);

        // ---------- Listar (extrato por conta) ----------
        var ids = await web.ObterIdsNaListagemAsync($"/MovimentoBancario/Index/{conta}");
        var movId = Assert.Single(ids);

        // ---------- Detalhes ----------
        var cancelattionToken = new CancellationToken();
        var detalhes = await web.GetAsync($"/MovimentoBancario/Detalhes/{movId}");
        Assert.Equal(HttpStatusCode.OK, detalhes.StatusCode);
        Assert.Contains(descricao, await detalhes.Content.ReadAsStringAsync(cancelattionToken));

        // ---------- Alterar ----------
        var camposAlterar = new Dictionary<string, string>(camposBase) { ["Descricao"] = descricaoAlterada };
        var alterar = await web.AlterarAsync("MovimentoBancario", movId, camposAlterar);
        Assert.Equal(HttpStatusCode.Redirect, alterar.StatusCode);

        var detalhesAlterado = await web.GetAsync($"/MovimentoBancario/Detalhes/{movId}");
        Assert.Contains(descricaoAlterada, await detalhesAlterado.Content.ReadAsStringAsync(cancelattionToken));

        // ---------- Deletar ----------
        var deletar = await web.PostFormAsync(
            $"/MovimentoBancario/Deletar/{movId}",
            "/MovimentoBancario/Deletar",
            new Dictionary<string, string>
            {
                ["Id"] = movId.ToString(),
                ["ContaBancariaId"] = conta.ToString()
            });
        Assert.Equal(HttpStatusCode.Redirect, deletar.StatusCode);

        var idsAposDeletar = await web.ObterIdsNaListagemAsync($"/MovimentoBancario/Index/{conta}");
        Assert.DoesNotContain(movId, idsAposDeletar);
    }

    [Fact]
    public async Task DeveTransferirEConciliarMovimentoBancarioPeloAppCliente()
    {
        var web = fixture.CriarCliente();
        await web.RegistrarOrganizacaoEAutenticarAsync();

        var sufixo = FabricaEntidadesTeste.Sufixo();
        var centro = await web.CriarCentroClassificacaoAsync($"Centro Trf {sufixo}");
        var categoria = await web.CriarCategoriaAsync($"Categoria Trf {sufixo}");
        var pessoa = await web.CriarPessoaAsync($"Pessoa Trf {sufixo}");
        var origem = await web.CriarContaBancariaAsync($"Conta Origem {sufixo}");
        var destino = await web.CriarContaBancariaAsync($"Conta Destino {sufixo}");

        var hoje = DateTime.Today.ToString("yyyy-MM-dd");
        var competencia = DateTime.Today.ToString("yyyyMM");

        // ---------- Movimento simples (base para conciliação) ----------
        await web.IncluirAsync(
            "MovimentoBancario",
            new Dictionary<string, string>
            {
                ["Descricao"] = $"Movimento {sufixo}",
                ["TipoMovimento"] = "Debito",
                ["DataMovimento"] = hoje,
                ["Competencia"] = competencia,
                ["Valor"] = "50",
                ["PessoaId"] = pessoa.ToString(),
                ["CategoriaId"] = categoria.ToString(),
                ["CentroClassificacaoId"] = centro.ToString(),
                ["ContaBancariaId"] = origem.ToString()
            },
            $"/MovimentoBancario/Incluir?idContaBancaria={origem}");

        var movId = (await web.ObterIdsNaListagemAsync($"/MovimentoBancario/Index/{origem}")).Single();

        // ---------- Conciliar (tela de conciliação) ----------
        var conciliar = await web.GetAsync($"/MovimentoBancario/ConciliarMovimento/{movId}");
        Assert.Equal(HttpStatusCode.OK, conciliar.StatusCode);

        // ---------- Transferir ----------
        var transferirGet = await web.GetAsync($"/MovimentoBancario/Transferir?idContaBancaria={origem}");
        Assert.Equal(HttpStatusCode.OK, transferirGet.StatusCode);

        var transferir = await web.PostFormAsync(
            $"/MovimentoBancario/Transferir?idContaBancaria={origem}",
            "/MovimentoBancario/Transferir",
            new Dictionary<string, string>
            {
                ["Descricao"] = $"Transferencia {sufixo}",
                ["TipoMovimento"] = "Debito",
                ["DataMovimento"] = hoje,
                ["Competencia"] = competencia,
                ["Valor"] = "10",
                ["PessoaId"] = pessoa.ToString(),
                ["CategoriaId"] = categoria.ToString(),
                ["CentroClassificacaoId"] = centro.ToString(),
                ["ContaBancariaId"] = origem.ToString(),
                ["ContaBancariaDestinoId"] = destino.ToString()
            });
        Assert.Equal(HttpStatusCode.Redirect, transferir.StatusCode);

        // ---------- Remover a transferência gerada ----------
        Guid? movimentoComTransferencia = null;
        Guid? transferenciaId = null;

        foreach (var id in await web.ObterIdsNaListagemAsync($"/MovimentoBancario/Index/{origem}"))
        {
            var idsTransferencia = await web.ObterIdsPorParametroAsync(
                $"/MovimentoBancario/Alterar/{id}", "transferenciaId");

            if (idsTransferencia.Count == 0)
                continue;

            movimentoComTransferencia = id;
            transferenciaId = idsTransferencia[0];
            break;
        }

        Assert.NotNull(transferenciaId);

        var remover = await web.GetAsync(
            $"/MovimentoBancario/RemoverTransferenciaBancaria" +
            $"?movimentoId={movimentoComTransferencia}&transferenciaId={transferenciaId}");
        Assert.Equal(HttpStatusCode.Redirect, remover.StatusCode);
    }
}
