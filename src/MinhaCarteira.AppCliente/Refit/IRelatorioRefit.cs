using System;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.EvolucaoCreditos;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.EvolucaoGastos;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.EvolucaoSaldo;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.EvolucaoSaldoPeriodo;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.FluxoCaixa;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.GastosPorCategoriaPeriodo;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.MovimentoBancarioPeriodo;
using Refit;

namespace MinhaCarteira.AppCliente.Refit;

public interface IRelatorioRefit
{
    [Get("/fluxo-de-caixa/{ano}")]
    Task<RespostaServico<FluxoCaixaViewModel>> FluxoCaixa(int ano);

    [Get("/evolucao-saldo/{ano}/{mes}")]
    Task<RespostaServico<EvolucaoSaldoViewModel>> EvolucaoSaldo(int ano, int mes, Guid? contaBancariaId = null, string txtContasBancariasIds = null);

    [Get("/evolucao-gastos/{ano}/{mes}")]
    Task<RespostaServico<EvolucaoGastosViewModel>> EvolucaoGastos(int ano, int mes, Guid? contaBancariaId = null, string txtContasBancariasIds = null);

    [Get("/evolucao-creditos/{ano}/{mes}")]
    Task<RespostaServico<EvolucaoCreditosViewModel>> EvolucaoCreditos(int ano, int mes, Guid? contaBancariaId = null, string txtContasBancariasIds = null);

    [Get("/evolucao-saldo-periodo")]
    Task<RespostaServico<EvolucaoSaldoPeriodoViewModel>> EvolucaoSaldoPeriodo(DateTime dataInicial, DateTime dataFinal, Guid? contaBancariaId = null, string txtContasBancariasIds = null);

    [Get("/gastos-por-categoria-periodo")]
    Task<RespostaServico<GastosPorCategoriaPeriodoViewModel>> GastosPorCategoriaPeriodo(DateTime dataInicial, DateTime dataFinal, Guid? contaBancariaId = null, string txtContasBancariasIds = null);

    [Get("/movimento-bancario-periodo")]
    Task<RespostaServico<MovimentoBancarioPeriodoViewModel>> MovimentoBancarioPeriodo(DateTime dataInicial, DateTime dataFinal, Guid? contaBancariaId = null, string txtContasBancariasIds = null);
}
