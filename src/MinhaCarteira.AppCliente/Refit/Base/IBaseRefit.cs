using System;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using Refit;

namespace MinhaCarteira.AppCliente.Refit.Base;

public interface IBaseRefit<T, TPK> : IBaseLeituraRefit<T, TPK>
{
    [Put("/")]
    Task<RespostaServico<T>> Alterar(T item);

    [Post("/")]
    Task<RespostaServico<T>> Incluir(T item);

    [Delete("/{id}")]
    Task<RespostaServico<int>> Deletar(Guid id);

}
