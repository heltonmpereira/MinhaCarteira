using System;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;
using Refit;

namespace MinhaCarteira.AppCliente.Refit;

public interface IContaBancariaRefit : IBaseRefit<ContaBancariaViewModel, Guid>
{
    [Post("/incrementar-prioridade/{id}")]
    Task<RespostaServico<bool>> IncrementarPrioridade(Guid id);

    [Post("/decrementar-prioridade/{id}")]
    Task<RespostaServico<bool>> DecrementarPrioridade(Guid id);

    [Post("/reordenar")]
    Task<RespostaServico<bool>> Reordenar([Body] Guid[] idsOrdenados);

    [Post("/reativar/{id}")]
    Task<RespostaServico<bool>> Reativar(Guid id);

    [Post("/atualizar-saldos")]
    Task<RespostaServico<bool>> AtualizarSaldos();

    [Post("/obter-contas-visiveis-na-tela-inicial")]
    Task<RespostaPaginadaServico<ContaBancariaViewModel>> ObterContasVisiveisNaTelaInicial();
}
