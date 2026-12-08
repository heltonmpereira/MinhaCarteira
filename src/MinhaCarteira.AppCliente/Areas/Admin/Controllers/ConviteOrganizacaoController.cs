using System;
using System.Threading.Tasks;
using Dhani.Utilitarios.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Refit;
using MinhaCarteira.AppCliente.ViewModel;
using Refit;

namespace MinhaCarteira.AppCliente.Areas.Admin.Controllers;

public class ConviteOrganizacaoController(
    IConviteOrganizacaoRefit servico,
    IHttpContextAccessor httpContextAccessor)
    : Base.BaseAdminController<ConviteOrganizacaoViewModel, Guid, IConviteOrganizacaoRefit>(servico, httpContextAccessor)
{
    protected override string OrdenacaoPadrao { get; set; } = "DataCadastro";

    [HttpPost]
    public override async Task<IActionResult> Incluir(ConviteOrganizacaoViewModel item)
    {
        if (!ModelState.IsValid)
        {
            await InicializarObjeto(item);
            return View(item);
        }

        try
        {
            var resposta = await Servico.Incluir(item);

            if (resposta is { BemSucedido: true, Dados: not null })
            {
                var link = Url.Action(
                    "AceitarConvite",
                    "Login",
                    new { area = "", token = resposta.Dados.Token },
                    Request.Scheme);

                TempData["LinkConvite"] = link;
                TempData["LinkConviteEmail"] = resposta.Dados.Email;
            }

            TempData["RetornoApi"] = resposta.ToJson();

            return RedirectToAction(nameof(Index));
        }
        catch (ApiException ex)
        {
            var retornoApi = await ex
                .GetContentAsAsync<RespostaServico<ApiException>>()
                .ConfigureAwait(false);
            TempData["RetornoApi"] = retornoApi.ToJson();

            return RedirectToAction(nameof(Index));
        }
        catch (Exception e)
        {
            ModelState.AddModelError(string.Empty, e.Message);
            return View(item);
        }
    }
}
