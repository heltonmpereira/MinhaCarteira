using System;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico.Base;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;
using MinhaCarteira.Definicao.Modelo.Convite;

namespace MinhaCarteira.Definicao.Interface.Servico;

public interface IConviteOrganizacaoServico : IServico<ConviteOrganizacao, Guid, IConviteOrganizacaoRepositorio>
{
    Task<IRespostaServico<ConviteOrganizacaoPublico>> ObterConvitePublico(string token);

    Task<IRespostaServico<bool>> AceitarConvite(ConviteOrganizacaoAceite model);
}
