using System;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;
using Refit;

namespace MinhaCarteira.AppCliente.Refit;

public interface ISonhoRefit : IBaseRefit<SonhoViewModel, Guid>
{
    [Get("/gamificacao")]
    Task<RespostaServico<SonhoGamificacaoViewModel>> ObterGamificacao();
}
