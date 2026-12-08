using System;
using System.Net;
using System.Security.Cryptography;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;
using MinhaCarteira.Definicao.Modelo;
using MinhaCarteira.Definicao.Modelo.Convite;
using MinhaCarteira.Servico.Helper;
using MinhaCarteira.Servico.Servico.Base;

namespace MinhaCarteira.Servico.Servico;

public class ConviteOrganizacaoServico(IConviteOrganizacaoRepositorio repositorio)
    : BaseServico<ConviteOrganizacao, Guid, IConviteOrganizacaoRepositorio>(repositorio), IConviteOrganizacaoServico
{
    private const int DiasValidadePadrao = 7;

    public override async Task<IRespostaServico<ConviteOrganizacao>> Incluir(ConviteOrganizacao item)
    {
        item.Token = GerarToken();
        item.Aceito = false;
        item.DataAceite = null;

        if (item.DataExpiracao == default)
            item.DataExpiracao = DateTime.Now.AddDays(DiasValidadePadrao);

        var retorno = await base.Incluir(item).ConfigureAwait(false);
        retorno.Mensagem = retorno.BemSucedido
            ? "Convite gerado com sucesso."
            : retorno.Mensagem;

        return retorno;
    }

    public async Task<IRespostaServico<ConviteOrganizacaoPublico>> ObterConvitePublico(string token)
    {
        var convite = await Repositorio.ObterPorToken(token).ConfigureAwait(false);
        if (convite is null)
            return new RespostaServico<ConviteOrganizacaoPublico>(null, "Convite não localizado.")
            {
                BemSucedido = false,
                StatusCode = HttpStatusCode.NotFound
            };

        var expirado = convite.DataExpiracao < DateTime.Now;
        var publico = new ConviteOrganizacaoPublico
        {
            Email = convite.Email,
            NomeOrganizacao = convite.Organizacao?.Nome,
            Valido = !convite.Aceito && !expirado,
            Mensagem = convite.Aceito
                ? "Este convite já foi utilizado."
                : expirado
                    ? "Este convite expirou."
                    : null
        };

        return new RespostaServico<ConviteOrganizacaoPublico>(publico, "Convite localizado com sucesso.");
    }

    public async Task<IRespostaServico<bool>> AceitarConvite(ConviteOrganizacaoAceite model)
    {
        var convite = await Repositorio.ObterPorToken(model.Token).ConfigureAwait(false);
        if (convite is null || convite.Aceito || convite.DataExpiracao < DateTime.Now || convite.OrganizacaoId is null)
            return Falha("Convite inválido ou expirado.");

        if (await Repositorio.ExisteUsuario(convite.Email, model.Username).ConfigureAwait(false))
            return Falha("Este e-mail ou nome de usuário já está sendo utilizado.");

        var usuario = new Usuario
        {
            Nome = model.Nome,
            Sobrenome = model.Sobrenome,
            Email = convite.Email,
            Username = model.Username,
            PasswordHash = model.Password.CriptografarTexto()
        };

        await Repositorio.AceitarConvite(convite, usuario).ConfigureAwait(false);

        return new RespostaServico<bool>(true, "Convite aceito com sucesso. Bem-vindo(a)!");
    }

    private static IRespostaServico<bool> Falha(string mensagem) =>
        new RespostaServico<bool>(false, mensagem)
        {
            BemSucedido = false,
            StatusCode = HttpStatusCode.NotAcceptable
        };

    private static string GerarToken() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
}
