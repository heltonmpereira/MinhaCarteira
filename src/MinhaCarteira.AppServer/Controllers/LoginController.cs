using System;
using System.Threading.Tasks;
using Dhani.Utilitarios.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppServer.Controllers.Base;
using MinhaCarteira.AppServer.Helper;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Servico;
using MinhaCarteira.Definicao.Modelo;
using MinhaCarteira.Definicao.Modelo.Convite;
using MinhaCarteira.Definicao.Modelo.Usuario;
using MinhaCarteira.Servico.Helper;

namespace MinhaCarteira.AppServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController(
    ILoginServico servico,
    IConviteOrganizacaoServico conviteServico,
    IHttpContextAccessor httpContextAccessor)
    : PadraoApiController<ILoginServico>(servico, httpContextAccessor)
{
    protected override string PropriedadeValidacaoPosse => "OrganizacaoId";
    protected override string IdValidacaoPosse => IdOrganizacaoUsuarioLogado;

    private readonly IConviteOrganizacaoServico _conviteServico = conviteServico;

    [AllowAnonymous]
    [HttpPost()]
    public async Task<IActionResult> Login(UsuarioLogin loginInfo)
    {
        var retorno = await Servico.Login(loginInfo).ToResult();

        return retorno;
    }

    [AllowAnonymous]
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(OrganizacaoRegistro registro)
    {
        var org = new Organizacao
        {
            Nome = registro.Nome,
            Administrador = new Usuario().Mapear(registro.Administrador)
        };
        org.Administrador.PasswordHash = registro.Administrador.Password.CriptografarTexto();
        org.Administrador.Organizacao = org;

        var retorno = await Servico.Registrar(org).ToResult();

        return retorno;
    }

    [AllowAnonymous]
    [HttpGet("convite/{token}")]
    public async Task<IActionResult> ObterConvite(string token) =>
        await _conviteServico.ObterConvitePublico(token).ToResult();

    [AllowAnonymous]
    [HttpPost("aceitar-convite")]
    public async Task<IActionResult> AceitarConvite(ConviteOrganizacaoAceite model) =>
        await _conviteServico.AceitarConvite(model).ToResult();

    [AllowAnonymous]
    [HttpPost("redefinirSenha")]
    public async Task<IActionResult> RedefinirSenha(UsuarioSolicitacaoRedefinicaoSenha model)
    {
        var retorno = await Servico.RedefinirSenha(model).ToResult();

        return retorno;
    }

    [AllowAnonymous]
    [HttpPost("alterarSenhaComCodigoRedefinicao")]
    public async Task<IActionResult> AlterarSenhaComCodigoRedefinicao(UsuarioRedefinirSenha model) =>
        await Servico.AlterarSenhaComCodigoRedefinicao(model).ToResult();

    [HttpPut("alterarSenha")]
    public async Task<IActionResult> AlterarSenha(AlterarSenha model) =>
        await Servico.AlterarSenha(model).ToResult();

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var resposta = await Servico.ObterPorId(id).ToResult();
    
        return ConfrontarUsuarioLogadoEProprietario<Usuario>(resposta);
    }

    [HttpPut]
    public async Task<IActionResult> Alterar(Usuario item)
    {
        if (item.Id.ToString() != IdUsuarioLogado)
        {
            var erro = new Exception("Dados inválidos");
            var retorno = new RespostaServico<Exception>(erro, erro.Message);
            return BadRequest(retorno);
        }

        return await Servico.Alterar(item).ToResult();
    }

    [Authorize(Roles = "superadmin,admin")]
    [HttpGet("acessar-como/{id}")]
    public async Task<IActionResult> AcessarComo(Guid id)
    {
        var orgSolicitante = User.FindFirst("OrganizacaoId")?.Value;
        var ehSuperAdmin = User.IsInRole("superadmin");

        return await Servico.AcessarComo(id, orgSolicitante, ehSuperAdmin).ToResult();
    }
}