using System;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;

namespace MinhaCarteira.AppCliente.Refit;

public interface IUsuarioRefit : IBaseRefit<UsuarioViewModel, Guid>
{
}
