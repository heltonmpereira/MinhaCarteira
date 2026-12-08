using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Dhani.Utilitarios.Helper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppCliente.Controllers.Base;
using MinhaCarteira.AppCliente.Controllers.Interface;
using MinhaCarteira.AppCliente.Filter;
using MinhaCarteira.AppCliente.Helper;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Models.Interface.Resposta;
using MinhaCarteira.AppCliente.Models.Usuario;
using MinhaCarteira.AppCliente.Refit;
using MinhaCarteira.AppCliente.ViewModel;
using MinhaCarteira.AppCliente.ViewModel.Login;
using Newtonsoft.Json;
using Refit;

namespace MinhaCarteira.AppCliente.Controllers;

//[AllowAnonymous]
[Microsoft.AspNetCore.Authorization.Authorize]
public class LoginController(ILoginRefit servico) : PadraoController, IControllerServico<ILoginRefit>
{
    public ILoginRefit Servico { get; } = servico;

    public virtual Task InicializarObjeto(object instancia)
    {
        //if (instancia == null)
        return Task.CompletedTask;
    }

    [AllowAnonymous]
    public IActionResult NaoAutorizado(string returnUrl)
    {
        ModelState.AddModelError(string.Empty, "Acesso não autorizado.");
        return View(nameof(Index));
    }
    [AllowAnonymous]
    public IActionResult Index(string returnUrl)
    {
        var model = new LoginViewModel
        {
            ReturnUrl = returnUrl
        };

        return View(model);
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Index(LoginViewModel conta)
    {
        if (!ModelState.IsValid)
            return View(conta);

        try
        {
            var view = await this.ChamarServicoProsseguirIndex<UsuarioToken, UsuarioViewModel, Guid, ILoginRefit>(
                model: conta,
                obterResposta: servico => servico.Logar(conta),
                nomePropriedade: "Dados",
                actionSucesso: "Logar",
                action: "Index");

            if (view is ViewResult result)
            {
                var retornoApi = result.ViewData.FirstOrDefault().Value as IRespostaServico<Exception>;
                ModelState.AddModelError(string.Empty, retornoApi.MensagemErro);
                result.ViewData.Clear();

                return view;
            }

            if (view is RedirectToActionResult redirect)
            {
                var value = redirect.RouteValues?.Values?.FirstOrDefault();
                var usuarioToken = value as UsuarioToken;
                usuarioToken.ManterConectado = conta.ManterConectado;
                await ArmazenarLoginEmCookie(usuarioToken);
                return Url.IsLocalUrl(conta.ReturnUrl)
                    ? Redirect(conta.ReturnUrl)
                    : RedirectToAction("Index", "Home");
            }
        }
        catch (ApiException ex)
        {
            var retornoApi = await ex
                .GetContentAsAsync<RespostaServico<ApiException>>()
                .ConfigureAwait(false);

            ModelState.AddModelError(string.Empty, retornoApi.Mensagem);
        }
        catch (Exception e)
        {
            ModelState.AddModelError(string.Empty, e.Message);
        }

        return View(conta);
    }
    private async Task ArmazenarLoginEmCookie(UsuarioToken user, string usuarioLogado = "", string usuarioLogadoId = "")
    {
        var claimsIdentity = new ClaimsIdentity(
        [
            new("UsuarioId", user.Id.ToString()),
            new("OrganizacaoId", user.OrganizacaoId.ToString()),
            new(ClaimTypes.Name, user.Nome),
            new(ClaimTypes.Surname, user.Sobrenome),
            new(ClaimTypes.NameIdentifier, user.Username),
            new("FullName", user.NomeCompleto ?? user.Username),
            new("AcessadoVia", usuarioLogado),
            new("AcessadoViaId", usuarioLogadoId)
        ], Constante.NOME_COOKIE_ASPNET);

        claimsIdentity.AddClaims(
            [.. user.Roles.Select(s => new Claim(ClaimTypes.Role, s.Trim().ToLower()))]);

        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
        var props = new AuthenticationProperties()
        {
            AllowRefresh = true
        };
        if (user.ManterConectado)
        {
            props.IsPersistent = true;
            props.ExpiresUtc = user.DataExpericaoToken.ToUniversalTime();
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            claimsPrincipal,
            props);

        Response.CriarCookie(Constante.NOME_COOKIE_BEARER, user.TokenAcesso);
    }

    [AllowAnonymous]
    public IActionResult Voltar(string returnUrl)
    {
        return Url.IsLocalUrl(returnUrl)
            ? Redirect(returnUrl)
            : RedirectToAction("Index", "Home");
    }

    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "superadmin,admin")]
    public async Task<IActionResult> AcessarComo(Guid id, bool sairAcessoComo = false)
    {
        var idUsuarioLogado = User.FindFirstValue("UsuarioId");
        if (idUsuarioLogado == null || idUsuarioLogado == id.ToString())
        {
            var msg = "Escolha outro usuário para simular o acesso";
            var excecao = new RespostaServico<Exception>(new Exception(msg));
            TempData["RetornoApi"] = excecao.ToJson();
            return RedirecionarPaginaInicialArea("Admin", "Usuario");
        }

        var view = await this.ChamarServicoView<UsuarioToken, Guid, ILoginRefit>(id, servico => servico.AcessarComo(id));

        if (view is ViewResult result)
        {
            if (result.Model != null && result.Model is UsuarioToken token)
            {
                var usuarioLogado = User.FindFirstValue("FullName");
                var tokenAdmin = Request.Cookies[Constante.NOME_COOKIE_BEARER];

                await Logout();

                if (sairAcessoComo)
                    await ArmazenarLoginEmCookie(token);
                else
                {
                    if (!string.IsNullOrWhiteSpace(tokenAdmin))
                        Response.CriarCookie(Constante.NOME_COOKIE_BEARER_ACESSAR_COMO, tokenAdmin);

                    await ArmazenarLoginEmCookie(token, usuarioLogado, idUsuarioLogado);
                }

                return RedirecionarPaginaInicialSite();
            }

            var retornoApi = result.ViewData.FirstOrDefault().Value;
            TempData["RetornoApi"] = retornoApi.ToJson();
        }
        return RedirecionarPaginaInicialArea("Admin", "Usuario");
    }

    private const string ChaveSessaoRegistroConta = "RegistroContaUsuario";

    [AllowAnonymous]
    public IActionResult Registrar()
    {
        return View(new RegistrarUsuarioViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    public IActionResult Registrar(RegistrarUsuarioViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        HttpContext.Session.SetString(ChaveSessaoRegistroConta, model.ToJson());

        return RedirectToAction(nameof(RegistrarOrganizacao));
    }

    [AllowAnonymous]
    public IActionResult RegistrarOrganizacao()
    {
        if (string.IsNullOrWhiteSpace(HttpContext.Session.GetString(ChaveSessaoRegistroConta)))
            return RedirectToAction(nameof(Registrar));

        return View(new RegistrarOrganizacaoViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> RegistrarOrganizacao(RegistrarOrganizacaoViewModel model)
    {
        var contaJson = HttpContext.Session.GetString(ChaveSessaoRegistroConta);
        if (string.IsNullOrWhiteSpace(contaJson))
            return RedirectToAction(nameof(Registrar));

        if (!ModelState.IsValid)
            return View(model);

        var conta = JsonConvert.DeserializeObject<RegistrarUsuarioViewModel>(contaJson);
        model.Administrador = conta;

        try
        {
            var resposta = await Servico.Registrar(model);
            if (resposta is not { BemSucedido: true, Dados: not null })
            {
                TempData["FalhaResult"] = resposta.ToJson();
                return RedirectToAction(nameof(RegistrarOrganizacao));
            }

            HttpContext.Session.Remove(ChaveSessaoRegistroConta);

            var login = await Servico.Logar(new LoginViewModel
            {
                Username = conta.Username,
                Password = conta.Password
            });

            if (login is not { BemSucedido: true, Dados: not null })
            {
                TempData["FalhaResult"] = login.ToJson();
                return RedirectToAction(nameof(Index));
            }

            await ArmazenarLoginEmCookie(login.Dados);

            return RedirectToAction("Index", "Home");
        }
        catch (ApiException ex)
        {
            var retornoApi = await ex
                .GetContentAsAsync<RespostaServico<ApiException>>()
                .ConfigureAwait(false);
            TempData["FalhaResult"] = retornoApi.ToJson();

            return RedirectToAction(nameof(RegistrarOrganizacao));
        }
        catch (Exception e)
        {
            ModelState.AddModelError(string.Empty, e.Message);
            return View(model);
        }
    }

    [AllowAnonymous]
    public async Task<IActionResult> AceitarConvite(string token)
    {
        var model = new AceitarConviteViewModel { Token = token };

        if (string.IsNullOrWhiteSpace(token))
        {
            model.Valido = false;
            model.Mensagem = "Convite inválido.";
            return View(model);
        }

        var resposta = await Servico.ObterConvite(token);

        if (resposta is not { BemSucedido: true, Dados: not null })
        {
            model.Valido = false;
            model.Mensagem = resposta?.MensagemErro
                ?? resposta?.Mensagem
                ?? "Convite inválido ou expirado.";
            return View(model);
        }

        model.Email = resposta.Dados.Email;
        model.NomeOrganizacao = resposta.Dados.NomeOrganizacao;
        model.Valido = resposta.Dados.Valido;
        model.Mensagem = resposta.Dados.Mensagem;

        return View(model);
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> AceitarConvite(AceitarConviteViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var resposta = await Servico.AceitarConvite(model);

            if (resposta is not { BemSucedido: true })
            {
                ModelState.AddModelError(string.Empty, resposta?.MensagemErro
                    ?? resposta?.Mensagem
                    ?? "Não foi possível aceitar o convite.");
                return View(model);
            }

            var login = await Servico.Logar(new LoginViewModel
            {
                Username = model.Username,
                Password = model.Password
            });

            if (login is { BemSucedido: true, Dados: not null })
            {
                await ArmazenarLoginEmCookie(login.Dados);
                return RedirectToAction("Index", "Home");
            }

            TempData["FalhaResult"] = login.ToJson();
            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            var retornoApi = await ex
                .GetContentAsAsync<RespostaServico<ApiException>>()
                .ConfigureAwait(false);
            ModelState.AddModelError(string.Empty, retornoApi?.Mensagem ?? ex.Message);
        }
        catch (Exception e)
        {
            ModelState.AddModelError(string.Empty, e.Message);
        }

        return View(model);
    }

    public async Task<IActionResult> Sair()
    {
        await Logout().ConfigureAwait(false);

        return RedirecionarPaginaInicialSite();
    }
    public async Task<IActionResult> SairAcessoComo()
    {
        var idUsuarioLogado = User.FindFirstValue("AcessadoViaId");
        var tokenAdmin = Request.Cookies[Constante.NOME_COOKIE_BEARER_ACESSAR_COMO];

        if (string.IsNullOrWhiteSpace(idUsuarioLogado) || string.IsNullOrWhiteSpace(tokenAdmin))
        {
            await Logout().ConfigureAwait(false);
            return RedirecionarPaginaInicialSite();
        }

        var resposta = await Servico.AcessarComoComToken(new Guid(idUsuarioLogado), $"Bearer {tokenAdmin}");

        if (resposta?.Dados is null)
            return RedirecionarPaginaInicialArea("Admin", "Usuario");

        await Logout().ConfigureAwait(false);
        await ArmazenarLoginEmCookie(resposta.Dados);

        return RedirecionarPaginaInicialSite();
    }
    private async Task Logout()
    {
        Response.Cookies.Delete(Constante.NOME_COOKIE_BEARER);
        Response.Cookies.Delete(Constante.NOME_COOKIE_BEARER_ACESSAR_COMO);

        await HttpContext
            .SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme)
            .ConfigureAwait(false);
    }

    [AllowAnonymous]
    public IActionResult RedefinirSenha()
    {
        return View();
    }
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> RedefinirSenha(SolicitarRedefinicaoSenhaViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var view = await this.ChamarServicoProsseguirIndex<
            RedefinirSenhaViewModel,
            UsuarioViewModel,
            Guid,
            ILoginRefit>(
                model: model,
                obterResposta: servico => servico.RedefinirSenha(model),
                nomePropriedade: "Dados.CodigoRedefinicaoSenha;Dados.id",
                actionSucesso: nameof(SolicitarAlteracaoSenhaComCodigoRedefinicao));

        if (view is ViewResult result)
        {
            var retornoApi = result.ViewData.FirstOrDefault().Value as IRespostaServico<Exception>;
            ModelState.AddModelError(string.Empty, retornoApi.MensagemErro);
            result.ViewData.Clear();

            return view;
        }

        return view;
    }

    [AllowAnonymous]
    [Route("[controller]/[action]/{id}/{codigoRedefinicaoSenha}")]
    public IActionResult SolicitarAlteracaoSenhaComCodigoRedefinicao(string id, string codigoRedefinicaoSenha)
    {
        var model = new RedefinirSenhaViewModel()
        {
            Id = new Guid(id),
            CodigoRedefinicaoSenha = codigoRedefinicaoSenha
        };
        return View(nameof(AlterarSenhaComCodigoRedefinicao), model);
    }
    [AllowAnonymous]
    [HttpPost]
    [Route("[controller]/[action]")]
    public async Task<IActionResult> AlterarSenhaComCodigoRedefinicao(RedefinirSenhaViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        return await this.ChamarServicoProsseguirIndex<bool, UsuarioViewModel, Guid, ILoginRefit>(model, servico => servico.AlterarSenhaComCodigoRedefinicao(model));
    }

    [ConfrontarUsuarioLogado]
    public async Task<IActionResult> MeuPerfil(Guid id)
    {
        return await this.ChamarServicoView<UsuarioViewModel, Guid, ILoginRefit>(id, servico => servico.ObterPorId(id));
    }
    [HttpPost]
    [ConfrontarUsuarioLogado]
    public async Task<IActionResult> MeuPerfil(UsuarioViewModel model)
    {
        if (model.Id.ToString() != User.FindFirstValue("UsuarioId"))
        {
            ModelState.AddModelError(string.Empty, "Dados inválidos.");
            return View(model);
        }

        return await this.ChamarServicoProsseguirHomeIndex<UsuarioViewModel, Guid, ILoginRefit>(model, servico => servico.Alterar(model));
    }

    [AllowAnonymous]
    public IActionResult AlterarSenha(Guid id)
    {
        var model = new AlterarSenhaViewModel { Id = id };

        return View(model);
    }
    [AllowAnonymous]
    [HttpPost]
    [Route("[controller]/[action]")]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        return await this.ChamarServicoProsseguirIndex<bool, UsuarioViewModel, Guid, ILoginRefit>(model, servico => servico.AlterarSenha(model));
    }
}