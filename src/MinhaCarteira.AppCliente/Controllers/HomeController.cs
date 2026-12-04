using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppCliente.Controllers.Base;
using MinhaCarteira.AppCliente.Refit;
using MinhaCarteira.AppCliente.ViewModel;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.EvolucaoSaldo;
using Refit;

namespace MinhaCarteira.AppCliente.Controllers;

[AllowAnonymous]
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

        DashboardResumoViewModel resumo = null;
        EvolucaoSaldoViewModel evolucao = null;

        try
        {
            var resumoRequest = await servico.ObterDashboardResumo(id);
            resumo = resumoRequest?.Dados?.FirstOrDefault();

            if (int.TryParse(id.Substring(0, 4), out var ano) && int.TryParse(id.Substring(4, 2), out var mes))
            {
                var evolucaoRequest = await relatorioServico.EvolucaoSaldo(ano, mes);
                evolucao = evolucaoRequest?.Dados;
            }
        }
        catch (ApiException)
        {
            // Falha silenciosa: os gráficos são complementares e apenas não serão exibidos.
        }
        catch (Exception)
        {
            // Falha silenciosa: os gráficos são complementares e apenas não serão exibidos.
        }

        return PartialView("_PartialGraficos", new Tuple<DashboardResumoViewModel, EvolucaoSaldoViewModel>(resumo, evolucao));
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
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(null, null, apiEx.Content);
#else
            var retorno = new Tuple<string, IList<DashboardMonitorViewModel>, string>(null, null, apiEx.Message);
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
}