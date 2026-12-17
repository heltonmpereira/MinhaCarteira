using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppCliente.Controllers.Base;
using MinhaCarteira.AppCliente.Refit;
using MinhaCarteira.AppCliente.ViewModel;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.EvolucaoSaldo;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.GastosPorCategoriaPeriodo;
using Refit;

namespace MinhaCarteira.AppCliente.Controllers;

[Microsoft.AspNetCore.Authorization.Authorize]
public class HomeController(IHomeRefit servico, IContaBancariaRefit contaBancariaServico, IRelatorioRefit relatorioServico)
    : PadraoController
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public async Task<PartialViewResult> PartialMonitores(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
                id = DateTime.Now.ToString("yyyyMM");

            var monitorRequest = await servico.ObterDashboardMonitores(id);
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(id, monitorRequest.Dados, null);
            return PartialView("_PartialMonitores", retorno);
        }
        catch (ApiException apiEx)
        {
#if DEBUG
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(null, null, apiEx.Content);
#else
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(null, null, apiEx.Message);
#endif
            return PartialView("_PartialMonitores", retorno);
        }
        catch (Exception ex)
        {
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(null, null, ex.Message);
            return PartialView("_PartialMonitores", retorno);
        }
    }

    public async Task<PartialViewResult> PartialResumo(string id)
    {
        try
        {
            if (string.IsNullOrEmpty(id))
                id = DateTime.Now.ToString("yyyyMM");

            var dashboardRequest = await servico.ObterDashboardResumo(id);
            var retorno = new Tuple<DashboardResumoViewModel, string>(dashboardRequest.Dados.FirstOrDefault(), id);
            return PartialView("_PartialResumo", retorno);
            //var retorno = new Tuple<string, IList<DashboardResumoViewModel>, string>(id, dashboardRequest.Dados, null);
            //return PartialView("_PartialMonitores", retorno);
        }
        catch (ApiException apiEx)
        {
#if DEBUG
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(null, null, apiEx.Content);
#else
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(null, null, apiEx.Message);
#endif
            return PartialView("_PartialMonitores", retorno);
        }
        catch (Exception ex)
        {
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(null, null, ex.Message);
            return PartialView("_PartialMonitores", retorno);
        }
    }

    public async Task<PartialViewResult> PartialGraficos(string id)
    {
        if (string.IsNullOrEmpty(id))
            id = DateTime.Now.ToString("yyyyMM");

        // Mês selecionado: o gráfico de evolução usa esse valor para ancorar a janela.
        ViewBag.Mes = id;

        GastosPorCategoriaPeriodoViewModel gastos = null;
        EvolucaoSaldoViewModel evolucao = null;

        try
        {
            if (int.TryParse(id.Substring(0, 4), out var ano) && int.TryParse(id.Substring(4, 2), out var mes))
            {
                var dataInicial = new DateTime(ano, mes, 1);
                var dataFinal = dataInicial.AddMonths(1).AddDays(-1);

                // Dispara as duas sem aguardar em sequência.
                var gastosTask = BuscarGastosPorCategoriaAsync(dataInicial, dataFinal);
                var evolucaoTask = BuscarEvolucaoSaldoAsync(ano, mes);

                await Task.WhenAll(gastosTask, evolucaoTask);

                gastos = gastosTask.Result;
                evolucao = evolucaoTask.Result;
            }
        }
        catch (ApiException) { }
        catch (Exception) { }

        return PartialView("_PartialGraficos",
            new Tuple<GastosPorCategoriaPeriodoViewModel, EvolucaoSaldoViewModel>(gastos, evolucao));
    }

    private async Task<GastosPorCategoriaPeriodoViewModel> BuscarGastosPorCategoriaAsync(DateTime dataInicial, DateTime dataFinal)
    {
        try
        {
            var resp = await relatorioServico.GastosPorCategoriaPeriodo(dataInicial, dataFinal);
            return resp?.Dados;
        }
        catch
        {
            return null; // falha isolada: não derruba a evolução do saldo
        }
    }

    private async Task<EvolucaoSaldoViewModel> BuscarEvolucaoSaldoAsync(int ano, int mes)
    {
        try
        {
            var resp = await relatorioServico.EvolucaoSaldo(ano, mes);
            return resp?.Dados;
        }
        catch
        {
            return null;
        }
    }

    public async Task<PartialViewResult> PartialContasBancarias()
    {
        try
        {
            var response = await contaBancariaServico.ObterContasVisiveisNaTelaInicial();
            var retorno = new Tuple<IList<ContaBancariaViewModel>, string>(response.Dados, null);
            return PartialView("_PartialContasBancarias", retorno);
        }
        catch (ApiException apiEx)
        {
#if DEBUG
            var retorno = new Tuple<IList<ContaBancariaViewModel>, string>(null, apiEx.Content);
#else
            var retorno = new Tuple<IList<ContaBancariaViewModel>, string>(null, apiEx.Message);
#endif
            return PartialView("_PartialContasBancarias", retorno);
        }
        catch (Exception ex)
        {
            var retorno = new Tuple<IList<ContaBancariaViewModel>, string>(null, ex.Message);
            return PartialView("_PartialContasBancarias", retorno);
        }
    }

    public async Task<PartialViewResult> PartialBuscaGlobal(string termo)
    {
        IList<ItemBuscaGlobalViewModel> resultados = [];
        string erro = null;

        try
        {
            if (!string.IsNullOrWhiteSpace(termo))
            {
                var resposta = await servico.BuscaGlobal(termo.Trim());
                resultados = resposta?.Dados ?? [];
            }
        }
        catch (ApiException apiEx)
        {
#if DEBUG
            erro = apiEx.Content;
#else
            erro = apiEx.Message;
#endif
        }
        catch(Exception ex)
        {
            erro = ex.Message;
        }

        ViewBag.Termo = termo;
        ViewBag.Erro = erro;
                            
        return PartialView("_PartialBuscaGlobal", resultados);
    }

    public async Task<JsonResult> EvolucaoMensal(string id, int meses = 12)
    {
        var hoje = DateTime.Now;
        var cultura = new System.Globalization.CultureInfo("pt-BR");

        // Fim da janela: o mês selecionado na tela; sem ele, o mês atual.
        var mesReferencia = new DateTime(hoje.Year, hoje.Month, 1);
        if (!string.IsNullOrWhiteSpace(id) && id.Length >= 6 &&
            int.TryParse(id.Substring(0, 4), out var ano) &&
            int.TryParse(id.Substring(4, 2), out var mes) &&
            mes is >= 1 and <= 12)
        {
            mesReferencia = new DateTime(ano, mes, 1);
        }

        var limite = new SemaphoreSlim(6, 6); // no máximo 6 chamadas simultâneas

        async Task<DashboardResumoViewModel> BuscarComLimiteAsync(DateTime referencia)
        {
            await limite.WaitAsync();
            try { return await BuscarResumoAsync(referencia); }
            finally { limite.Release(); }
        }
        
        // Competências em ordem cronológica (mais antigo -> mais recente), terminando no mês selecionado.
        var referencias = Enumerable.Range(0, meses)
            .Select(i => mesReferencia.AddMonths(-(meses - 1 - i)))
            .ToList();

        // Dispara TODAS as chamadas sem aguardar em sequência.
        var tarefas = referencias.Select(BuscarComLimiteAsync).ToList();
        var resumos = await Task.WhenAll(tarefas);

        // Task.WhenAll preserva a ordem do array: índice casa com a referência.
        var itens = referencias.Select((referencia, i) => new
        {
            rotulo = referencia.ToString("MMM/yy", cultura),
            despesasPrevistas = resumos[i].DespesasPrevistas,
            despesasRealizadas = resumos[i].DespesasRealizadas,
            receitasPrevistas = resumos[i].ReceitasPrevistas,
            receitasRealizadas = resumos[i].ReceitasRealizadas
        }).ToList();

        return Json(itens);
    }

    private async Task<DashboardResumoViewModel> BuscarResumoAsync(DateTime referencia)
    {
        try
        {
            var resp = await servico.ObterDashboardResumo(referencia.ToString("yyyyMM"));
            return resp?.Dados?.FirstOrDefault() ?? new DashboardResumoViewModel();
        }
        catch
        {
            // Falha isolada por mês: um erro não derruba as outras 11 chamadas.
            return new DashboardResumoViewModel();
        }
    }
}