using System;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using Refit;

namespace MinhaCarteira.AppCliente.Refit.Base;

public interface IBaseLeituraRefit<T, TPK>
{
    [Get("/")]
    Task<RespostaPaginadaServico<T>> Navegar(string criterioJson, bool exibirRegistrosDeletados);

    [Get("/{id}")]
    Task<RespostaServico<T>> ObterPorId(Guid id);
}
