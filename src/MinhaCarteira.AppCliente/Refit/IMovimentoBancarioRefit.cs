using System;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;
using Refit;

namespace MinhaCarteira.AppCliente.Refit;

public interface IMovimentoBancarioRefit : IBaseRefit<MovimentoBancarioViewModel, Guid>
{
    [Post("/transferir")]
    Task<RespostaServico<bool>> Transferir(MovimentoBancarioTransferenciaViewModel item);

    [Post("/conciliar-movimento")]
    Task<RespostaServico<int>> ConciliarMovimento(Guid idMovimento, string idParcelas);

    [Post("/remover-transferencia-bancaria")]
    Task<RespostaServico<int>> RemoverTransferenciaBancaria(Guid id, Guid transferenciaId);
}
