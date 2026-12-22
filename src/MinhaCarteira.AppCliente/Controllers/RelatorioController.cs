using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Dhani.Utilitarios.Filtro;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppCliente.Controllers.Base;
using MinhaCarteira.AppCliente.Filter;
using MinhaCarteira.AppCliente.Helper;
using MinhaCarteira.AppCliente.Refit;
using MinhaCarteira.AppCliente.ViewModel.Relatorio;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.EvolucaoCreditos;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.EvolucaoGastos;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.FluxoCaixa;
using Newtonsoft.Json;

namespace MinhaCarteira.AppCliente.Controllers;

[BreadcrumbActionFilter]
public class RelatorioController(IRelatorioRefit servico, IContaBancariaRefit contaBancariaServico) : PadraoController
{
    protected IRelatorioRefit Servico { get; set; } = servico;
    protected IContaBancariaRefit ContaBancariaServico { get; set; } = contaBancariaServico;

    [HttpGet]
    public IActionResult FluxoCaixa() => View(new FluxoCaixaViewModel() { Ano = DateTime.Now.Year });

    [HttpPost]
    public async Task<IActionResult> FluxoCaixa(FluxoCaixaViewModel model)
    {
        var retorno = await Servico.FluxoCaixa(model.Ano);

        return View(retorno.Dados);
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard(int? ano = null, int[] meses = null, Guid? contaBancariaId = null, Guid[] contasBancariasIds = null)
    {
        var dataAtual = DateTime.Now;
        var anoSelecionado = ano ?? dataAtual.Year;

        var mesesSelecionados = (meses != null && meses.Length > 0)
            ? meses.Where(m => m >= 1 && m <= 12).Distinct().OrderBy(m => m).ToList()
            : [dataAtual.Month - 1, dataAtual.Month];

        if (mesesSelecionados.Count == 0)
            mesesSelecionados.Add(dataAtual.Month);

        // Normaliza os filtros de conta: se contasBancariasIds vier vazio, usa contaBancariaId (retrocompatibilidade)
        var contasSelecionadas = contasBancariasIds?
            .Where(g => g != Guid.Empty)
            .Distinct()
            .ToList();

        if ((contasSelecionadas == null || contasSelecionadas.Count == 0) && contaBancariaId.HasValue)
        {
            contasSelecionadas = new List<Guid> { contaBancariaId.Value };
        }

        var contasArray = contasSelecionadas != null && contasSelecionadas.Count > 0
            ? contasSelecionadas.ToArray()
            : null;
        var contaUnicaCompat = contasArray != null && contasArray.Length == 1 ? contasArray[0] : contaBancariaId;
        var txtContasIds = contasArray != null && contasArray.Length > 0 ? string.Join(',', contasArray) : null;

        var model = new DashboardRelatorioViewModel
        {
            Ano = anoSelecionado,
            Mes = mesesSelecionados.Last(),
            Meses = mesesSelecionados,
            ContaBancariaId = contaUnicaCompat,
            ContasBancariasIds = contasSelecionadas ?? new List<Guid>()
        };

        // Carrega as contas bancárias
        var filtro = new FiltroBase { Ordenacao = "Ordem, DataCadastro" };
        var json = JsonConvert.SerializeObject(filtro.OrganizarIdFiltros());
        var respostaContas = await ContaBancariaServico.Navegar(json, false);
        if (respostaContas.BemSucedido)
        {
            model.ContasBancarias = respostaContas.Dados;
        }

        // Mês principal (último selecionado) para manter EvolucaoSaldo e EvolucaoGastos legados
        var mesPrincipal = model.Mes;

        var respostaEvolucaoSaldo = await Servico.EvolucaoSaldo(anoSelecionado, mesPrincipal, contaUnicaCompat, txtContasIds);
        if (respostaEvolucaoSaldo.BemSucedido)
            model.EvolucaoSaldo = respostaEvolucaoSaldo.Dados;

        // Estrutura Multi-Meses
        var evolucoesPorMes = new Dictionary<int, EvolucaoGastosViewModel>();
        var mesesVM = new List<EvolucaoGastosMesViewModel>();
        var cultura = CultureInfo.CurrentCulture;
        int ordem = 0;
        foreach (var mes in mesesSelecionados)
        {
            var resp = await Servico.EvolucaoGastos(anoSelecionado, mes, contaUnicaCompat, txtContasIds);
            if (resp.BemSucedido && resp.Dados != null)
            {
                evolucoesPorMes[mes] = resp.Dados;
                mesesVM.Add(new EvolucaoGastosMesViewModel
                {
                    Ano = anoSelecionado,
                    Mes = mes,
                    Chave = $"{anoSelecionado}-{mes:D2}",
                    Nome = cultura.DateTimeFormat.GetMonthName(mes).ToUpperInvariant(),
                    Ordem = ordem++,
                    EhMaisRecente = mes == model.Mes
                });
            }
        }

        // Mantém a estrutura legada (para compatibilidade) se existir o mês principal
        if (evolucoesPorMes.TryGetValue(mesPrincipal, out var principal))
            model.EvolucaoGastos = principal;

        // Constrói o modelo unificado multi-mês
        model.EvolucaoGastosMultiMes = ConstruirModeloMultiMes(
            anoSelecionado,
            mesesSelecionados,
            mesesVM,
            evolucoesPorMes);

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> DashboardCreditos(int? ano = null, int[] meses = null, Guid? contaBancariaId = null, Guid[] contasBancariasIds = null)
    {
        var dataAtual = DateTime.Now;
        var anoSelecionado = ano ?? dataAtual.Year;

        var mesesSelecionados = (meses != null && meses.Length > 0)
            ? meses.Where(m => m >= 1 && m <= 12).Distinct().OrderBy(m => m).ToList()
            : [dataAtual.Month - 1, dataAtual.Month];

        if (mesesSelecionados.Count == 0)
            mesesSelecionados.Add(dataAtual.Month);

        var contasSelecionadas = contasBancariasIds?
            .Where(g => g != Guid.Empty)
            .Distinct()
            .ToList();

        if ((contasSelecionadas == null || contasSelecionadas.Count == 0) && contaBancariaId.HasValue)
        {
            contasSelecionadas = new List<Guid> { contaBancariaId.Value };
        }

        var contasArray = contasSelecionadas != null && contasSelecionadas.Count > 0
            ? contasSelecionadas.ToArray()
            : null;
        var contaUnicaCompat = contasArray != null && contasArray.Length == 1 ? contasArray[0] : contaBancariaId;
        var txtContasIds = contasArray != null && contasArray.Length > 0 ? string.Join(',', contasArray) : null;

        var model = new DashboardCreditosRelatorioViewModel
        {
            Ano = anoSelecionado,
            Mes = mesesSelecionados.Last(),
            Meses = mesesSelecionados,
            ContaBancariaId = contaUnicaCompat,
            ContasBancariasIds = contasSelecionadas ?? new List<Guid>()
        };

        var filtro = new FiltroBase { Ordenacao = "Ordem, DataCadastro" };
        var json = JsonConvert.SerializeObject(filtro.OrganizarIdFiltros());
        var respostaContas = await ContaBancariaServico.Navegar(json, false);
        if (respostaContas.BemSucedido)
        {
            model.ContasBancarias = respostaContas.Dados;
        }

        var mesPrincipal = model.Mes;

        var evolucoesPorMes = new Dictionary<int, EvolucaoCreditosViewModel>();
        var mesesVM = new List<EvolucaoCreditosMesViewModel>();
        var cultura = CultureInfo.CurrentCulture;
        int ordem = 0;
        foreach (var mes in mesesSelecionados)
        {
            var resp = await Servico.EvolucaoCreditos(anoSelecionado, mes, contaUnicaCompat, txtContasIds);
            if (resp.BemSucedido && resp.Dados != null)
            {
                evolucoesPorMes[mes] = resp.Dados;
                mesesVM.Add(new EvolucaoCreditosMesViewModel
                {
                    Ano = anoSelecionado,
                    Mes = mes,
                    Chave = $"{anoSelecionado}-{mes:D2}",
                    Nome = cultura.DateTimeFormat.GetMonthName(mes).ToUpperInvariant(),
                    Ordem = ordem++,
                    EhMaisRecente = mes == model.Mes
                });
            }
        }

        if (evolucoesPorMes.TryGetValue(mesPrincipal, out var principal))
            model.EvolucaoCreditos = principal;

        model.EvolucaoCreditosMultiMes = ConstruirModeloMultiMesCreditos(
            anoSelecionado,
            mesesSelecionados,
            mesesVM,
            evolucoesPorMes);

        return View(model);
    }

    private static EvolucaoCreditosMultiMesViewModel ConstruirModeloMultiMesCreditos(
        int ano,
        List<int> mesesSelecionados,
        List<EvolucaoCreditosMesViewModel> mesesVM,
        Dictionary<int, EvolucaoCreditosViewModel> evolucoesPorMes)
    {
        var diasMax = mesesSelecionados.Max(m => DateTime.DaysInMonth(ano, m));
        var itens = new List<EvolucaoCreditosMultiMesDiarioViewModel>(diasMax);
        var dataAtual = DateTime.Now;

        for (int dia = 1; dia <= diasMax; dia++)
        {
            var itemDia = new EvolucaoCreditosMultiMesDiarioViewModel { Dia = dia };
            foreach (var mesVM in mesesVM)
            {
                var diasNoMes = DateTime.DaysInMonth(ano, mesVM.Mes);
                decimal? acumulado = null;
                decimal diario = 0;

                if (dia <= diasNoMes && evolucoesPorMes.TryGetValue(mesVM.Mes, out var evolucao) && evolucao.Itens != null)
                {
                    var dadoDia = evolucao.Itens.FirstOrDefault(i => i.Dia == dia);
                    if (dadoDia != null)
                    {
                        diario = dadoDia.CreditosMesAtual;
                        acumulado = dadoDia.CreditosAcumuladosMesAtual;

                        var ehMesCorrente = ano == dataAtual.Year && mesVM.Mes == dataAtual.Month;
                        if (ehMesCorrente && dia > dataAtual.Day && dadoDia.CreditosMesAtual == 0)
                            acumulado = null;
                    }
                }

                itemDia.ValoresPorMes.Add(new EvolucaoCreditosValorMesViewModel
                {
                    ChaveMes = mesVM.Chave,
                    Mes = mesVM.Mes,
                    Ano = ano,
                    NomeMes = mesVM.Nome,
                    CreditosAcumulados = acumulado,
                    CreditosDiarios = diario
                });
            }
            itens.Add(itemDia);
        }

        return new EvolucaoCreditosMultiMesViewModel
        {
            Ano = ano,
            MesesSelecionados = mesesSelecionados,
            Meses = mesesVM,
            Itens = itens
        };
    }

    private static EvolucaoGastosMultiMesViewModel ConstruirModeloMultiMes(
        int ano,
        List<int> mesesSelecionados,
        List<EvolucaoGastosMesViewModel> mesesVM,
        Dictionary<int, EvolucaoGastosViewModel> evolucoesPorMes)
    {
        var diasMax = mesesSelecionados.Max(m => DateTime.DaysInMonth(ano, m));
        var itens = new List<EvolucaoGastosMultiMesDiarioViewModel>(diasMax);
        var dataAtual = DateTime.Now;

        for (int dia = 1; dia <= diasMax; dia++)
        {
            var itemDia = new EvolucaoGastosMultiMesDiarioViewModel { Dia = dia };
            foreach (var mesVM in mesesVM)
            {
                var diasNoMes = DateTime.DaysInMonth(ano, mesVM.Mes);
                decimal? acumulado = null;
                decimal diario = 0;

                if (dia <= diasNoMes && evolucoesPorMes.TryGetValue(mesVM.Mes, out var evolucao) && evolucao.Itens != null)
                {
                    var dadoDia = evolucao.Itens.FirstOrDefault(i => i.Dia == dia);
                    if (dadoDia != null)
                    {
                        diario = dadoDia.GastosMesAtual;
                        acumulado = dadoDia.GastosAcumuladosMesAtual;

                        // Para meses que não são o corrente OU dias que já passaram no mês corrente, mantém o valor
                        // Para dias futuros do mês atual, retorna null (como na lógica original)
                        var ehMesCorrente = ano == dataAtual.Year && mesVM.Mes == dataAtual.Month;
                        if (ehMesCorrente && dia > dataAtual.Day && dadoDia.GastosMesAtual == 0)
                            acumulado = null;
                    }
                }

                itemDia.ValoresPorMes.Add(new EvolucaoGastosValorMesViewModel
                {
                    ChaveMes = mesVM.Chave,
                    Mes = mesVM.Mes,
                    Ano = ano,
                    NomeMes = mesVM.Nome,
                    GastosAcumulados = acumulado,
                    GastosDiarios = diario
                });
            }
            itens.Add(itemDia);
        }

        return new EvolucaoGastosMultiMesViewModel
        {
            Ano = ano,
            MesesSelecionados = mesesSelecionados,
            Meses = mesesVM,
            Itens = itens
        };
    }

    [HttpGet]
    public async Task<IActionResult> EvolucaoSaldoPeriodo(DateTime? dataInicial = null, DateTime? dataFinal = null, Guid? contaBancariaId = null)
    {
        var dataAtual = DateTime.Now;
        var dataInicialSelecionada = dataInicial ?? new DateTime(dataAtual.Year, dataAtual.Month, 1);
        var dataFinalSelecionada = dataFinal ?? new DateTime(dataAtual.Year, dataAtual.Month, DateTime.DaysInMonth(dataAtual.Year, dataAtual.Month));

        var model = new EvolucaoSaldoPeriodoRelatorioViewModel
        {
            DataInicial = dataInicialSelecionada,
            DataFinal = dataFinalSelecionada,
            ContaBancariaId = contaBancariaId
        };

        // Carrega as contas bancárias
        var filtro = new FiltroBase { Ordenacao = "Ordem, DataCadastro" };
        var json = JsonConvert.SerializeObject(filtro.OrganizarIdFiltros());
        var respostaContas = await ContaBancariaServico.Navegar(json, false);
        if (respostaContas.BemSucedido)
        {
            model.ContasBancarias = respostaContas.Dados;
        }

        // Carrega os dados via Refit
        var respostaEvolucaoSaldoPeriodo = await Servico.EvolucaoSaldoPeriodo(dataInicialSelecionada, dataFinalSelecionada, contaBancariaId);
        if (respostaEvolucaoSaldoPeriodo.BemSucedido)
        {
            model.EvolucaoSaldoPeriodo = respostaEvolucaoSaldoPeriodo.Dados;
        }

        // Carrega os gastos por categoria no período
        var respostaGastosPorCategoria = await Servico.GastosPorCategoriaPeriodo(dataInicialSelecionada, dataFinalSelecionada, contaBancariaId);
        if (respostaGastosPorCategoria.BemSucedido)
        {
            var gastos = respostaGastosPorCategoria.Dados;
            if (gastos != null && gastos.Itens != null && gastos.TotalGastos > 0)
            {
                foreach (var item in gastos.Itens)
                {
                    item.Percentual = Math.Round((item.Valor / gastos.TotalGastos) * 100, 2);
                }
            }
            model.GastosPorCategoriaPeriodo = gastos;
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> MovimentoBancarioPeriodo(DateTime? dataInicial = null, DateTime? dataFinal = null, Guid[] contasBancariasIds = null)
    {
        var dataAtual = DateTime.Now;
        var dataInicialSelecionada = dataInicial ?? new DateTime(dataAtual.Year, dataAtual.Month, 1);
        var dataFinalSelecionada = dataFinal ?? new DateTime(dataAtual.Year, dataAtual.Month, DateTime.DaysInMonth(dataAtual.Year, dataAtual.Month));

        var contasSelecionadas = contasBancariasIds?
            .Where(g => g != Guid.Empty)
            .Distinct()
            .ToList() ?? new List<Guid>();

        var model = new MovimentoBancarioPeriodoRelatorioViewModel
        {
            DataInicial = dataInicialSelecionada,
            DataFinal = dataFinalSelecionada,
            ContasBancariasIds = contasSelecionadas
        };

        // Carrega as contas bancárias
        var filtro = new FiltroBase { Ordenacao = "Ordem, DataCadastro" };
        var json = JsonConvert.SerializeObject(filtro.OrganizarIdFiltros());
        var respostaContas = await ContaBancariaServico.Navegar(json, false);
        if (respostaContas.BemSucedido)
        {
            model.ContasBancarias = respostaContas.Dados;
        }

        var txtContasIds = contasSelecionadas.Count > 0 ? string.Join(',', contasSelecionadas) : null;

        var resposta = await Servico.MovimentoBancarioPeriodo(dataInicialSelecionada, dataFinalSelecionada, null, txtContasIds);
        if (resposta.BemSucedido)
        {
            model.MovimentoBancarioPeriodo = resposta.Dados;
        }

        return View(model);
    }
}

