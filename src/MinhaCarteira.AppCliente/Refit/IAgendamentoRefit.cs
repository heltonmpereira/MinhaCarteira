using System;
using System.Threading.Tasks;
using Dhani.Utilitarios.Filtro;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;
using Refit;

namespace MinhaCarteira.AppCliente.Refit;

public interface IAgendamentoRefit : IBaseRefit<AgendamentoViewModel, Guid>
{
    /* PARCELAS */
    [Post("/contas-a-vencer")]
    Task<RespostaPaginadaServico<AgendamentoParcelaViewModel>> ContasAVencer([Body] FiltroBase criterioJson, bool exibirRegistrosDeletados);

    [Get("/obter-parcela/{id}")]
    Task<RespostaServico<AgendamentoParcelaViewModel>> ObterParcelaPorId(Guid id);

    [Post("/alterar-parcela")]
    Task<RespostaServico<AgendamentoParcelaViewModel>> AlterarParcela(AgendamentoParcelaViewModel item);

    [Post("/deletar-parcela/{id}")]
    Task<RespostaServico<int>> DeletarParcela(Guid id);

    [Post("/pagar-parcela")]
    Task<RespostaServico<AgendamentoParcelaViewModel>> PagarParcela(AgendamentoParcelaViewModel item);

    [Post("/restaurar-condicao-parcela")]
    Task<RespostaServico<int>> RestaurarCondicaoParcela(Guid idParcela);

    [Post("/conciliar-parcela")]
    Task<RespostaServico<int>> ConciliarParcela(ConciliarParcelaRequestViewModel dados);

    [Post("/conciliar-parcelas-a-partir-dashboard-monitor")]
    Task<RespostaServico<bool>> ConciliarParcelasAPartirDashboardMonitor(string mesANo);

    [Post("/estender-parcelas-5-anos/{id}")]
    Task<RespostaServico<AgendamentoViewModel>> EstenderParcelasPor5Anos(Guid id);
}
