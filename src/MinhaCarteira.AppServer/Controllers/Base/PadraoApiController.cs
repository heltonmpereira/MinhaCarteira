using System;
using Dhani.Utilitarios.Filtro;
using Dhani.Utilitarios.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppServer.Model;
using MinhaCarteira.Definicao.Helper;
using MinhaCarteira.Definicao.Interface.Entidade;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;
using Newtonsoft.Json;

namespace MinhaCarteira.AppServer.Controllers.Base;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public abstract class PadraoApiController<TServico> : ControllerBase
{
    protected TServico Servico { get; }
    protected string IdUsuarioLogado { get; }
    protected bool UsuarioEhSuperAdmin { get; }
    protected string IdOrganizacaoUsuarioLogado { get; }
    protected virtual bool IgnorarValidacaoPosse { get; }
    protected virtual string IdValidacaoPosse => IdOrganizacaoUsuarioLogado;
    protected virtual string PropriedadeValidacaoPosse => "OrganizacaoId";
    protected virtual TipoFiltroRegistroEnum FiltroRegistros { get; set; } = TipoFiltroRegistroEnum.FiltrarPorUsuarioLogado;
    public IHttpContextAccessor HttpContextAccessor { get; }

    private PadraoApiController(IHttpContextAccessor httpContextAccessor)
    {
        HttpContextAccessor = httpContextAccessor;
        IdUsuarioLogado = httpContextAccessor.HttpContext?.User?.FindFirst("UsuarioId")?.Value;
        IdOrganizacaoUsuarioLogado = httpContextAccessor.HttpContext?.User?.FindFirst("OrganizacaoId")?.Value;
        UsuarioEhSuperAdmin = httpContextAccessor.HttpContext?.User?.IsInRole("superadmin") ?? false;
        IgnorarValidacaoPosse = UsuarioEhSuperAdmin;
    }
    protected PadraoApiController(TServico servico, IHttpContextAccessor httpContextAccessor) : this(httpContextAccessor)
    {
        Servico = servico;
    }

    public PadraoApiController()
    {
    }

    protected virtual ICriterio ObterFiltroInicial(string criterioJson)
    {
        var criterio = string.IsNullOrWhiteSpace(criterioJson)
            ? new FiltroBase()
            : JsonConvert.DeserializeObject<FiltroBase>(criterioJson);

        criterio?.RenderizarValor();

        // O filtro por proprietário (IProprietario / IProprietarioOpcional) agora é aplicado
        // no repositório (BaseRepositorio.AplicarFiltroProprietarioAtual). Aqui permanece
        // apenas o filtro por organização, que o repositório não cobre.
        if (FiltroRegistros == TipoFiltroRegistroEnum.FiltrarPorOrganizacaoLogada && !UsuarioEhSuperAdmin)
            criterio.AdicionarFiltroProprietario(IdOrganizacaoUsuarioLogado, "OrganizacaoId");

        return criterio;
    }

    protected void AtribuirItemAoUsuarioLogado<TEntidade>(TEntidade item)
    {
        if (!Guid.TryParse(IdUsuarioLogado, out var id))
            return;

        Guid? idOrganizacao = Guid.TryParse(IdOrganizacaoUsuarioLogado, out var org)
            ? org
            : null;

        var podeSobrescreverOpcional = !(UsuarioEhSuperAdmin || User.IsInRole("admin"));

        if (item is IProprietario proprietario)
            proprietario.ProprietarioId = id;
        else if (item is IProprietarioOpcional proprietarioOpcional && podeSobrescreverOpcional)
            proprietarioOpcional.ProprietarioId = id;

        if (item is IOrganizacao organizacao)
        {
            organizacao.CriadoPorUsuarioId = id;
            organizacao.OrganizacaoId = idOrganizacao;
        }
        else if (item is IOrganizacaoOpcional organizacaoOpcional && podeSobrescreverOpcional)
        {
            organizacaoOpcional.CriadoPorUsuarioId = id;
            organizacaoOpcional.OrganizacaoId = idOrganizacao;
        }
    }

    protected IActionResult ConfrontarUsuarioLogadoEProprietario<TEntidade>(
        IActionResult respostaServico, string nomePropriedade = null)
    {
        if (respostaServico is OkObjectResult ok && ok.Value is not IRespostaServico<TEntidade>)
            return new FalhaValidacaoUsuarioResult();

        return ConfrontarUsuarioLogadoEProprietario(respostaServico, nomePropriedade, typeof(TEntidade));
    }

    protected IActionResult ConfrontarUsuarioLogadoEProprietario(
        IActionResult respostaServico, string nomePropriedade = null, Type tipo = null)
    {
        if (IgnorarValidacaoPosse)
            return respostaServico;

        nomePropriedade ??= PropriedadeValidacaoPosse;

        if (string.IsNullOrWhiteSpace(IdValidacaoPosse))
            return new FalhaValidacaoUsuarioResult();

        if (respostaServico is OkObjectResult retornoOk)
        {
            var resposta = retornoOk.Value;

            if (resposta is null
                || (tipo != null && resposta is not IRespostaServico))
                return new FalhaValidacaoUsuarioResult();

            var dados = resposta.GetValue("Dados");
            if (dados is null)
                return new FalhaValidacaoUsuarioResult();

            var propProprietarioId = dados.GetValue(nomePropriedade);

            if (propProprietarioId != null && (Guid)propProprietarioId != new Guid(IdValidacaoPosse))
                return new FalhaValidacaoUsuarioResult();
        }

        return respostaServico;
    }
}
