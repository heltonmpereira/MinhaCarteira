using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;
using Refit;

namespace MinhaCarteira.AppCliente.Refit;

public interface IAporteSonhoRefit : IBaseRefit<AporteSonhoViewModel, Guid>
{
    [Get("/por-sonho/{sonhoId}")]
    Task<RespostaServico<IList<AporteSonhoViewModel>>> ObterPorSonho(Guid sonhoId);
}
