
using System;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;

namespace MinhaCarteira.AppCliente.Refit;

public interface ILogRefit : IBaseLeituraRefit<LogViewModel, Guid>
{
    //[Get("/")]
    //Task<RespostaPaginadaServico<LogViewModel>> Navegar(string criterioJson, bool exibirRegistrosDeletados);

    //[Get("/{id}")]
    //Task<RespostaServico<LogViewModel>> ObterPorId(Guid id);
}
