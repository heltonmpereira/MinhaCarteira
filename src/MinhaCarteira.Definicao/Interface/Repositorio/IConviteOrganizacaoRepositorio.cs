using System;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio.Base;

namespace MinhaCarteira.Definicao.Interface.Repositorio;

public interface IConviteOrganizacaoRepositorio : IRepositorio<ConviteOrganizacao, Guid>
{
    Task<ConviteOrganizacao> ObterPorToken(string token);

    Task<bool> ExisteUsuario(string email, string username);

    Task<Usuario> AceitarConvite(ConviteOrganizacao convite, Usuario usuario);
}
