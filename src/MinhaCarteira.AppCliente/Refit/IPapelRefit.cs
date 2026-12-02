using System;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;
using Refit;

namespace MinhaCarteira.AppCliente.Refit;

public interface IPapelRefit : IBaseRefit<PapelViewModel, Guid>
{
    [Put("/atualizar-usuarios")]
    Task<RespostaServico<PapelViewModel>> AtualizarUsuarios(Guid id, Guid[] idsUsuario);
}
