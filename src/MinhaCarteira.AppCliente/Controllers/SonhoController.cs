using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dhani.Utilitarios.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppCliente.Controllers.Base;
using MinhaCarteira.AppCliente.Filter;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Refit;
using MinhaCarteira.AppCliente.ViewModel;
using Newtonsoft.Json.Linq;

namespace MinhaCarteira.AppCliente.Controllers;

[BreadcrumbActionFilter]
public class SonhoController(
    ISonhoRefit servico,
    IAporteSonhoRefit aporteServico,
    IHttpContextAccessor httpContextAccessor)
    : BaseController<SonhoViewModel, Guid, ISonhoRefit>(servico, httpContextAccessor)
{
    private readonly IAporteSonhoRefit _aporteServico = aporteServico;

    protected override string OrdenacaoPadrao { get; set; } = "Nome";

    public override async Task<IActionResult> Index(int page = 1)
    {
        var retorno = await base.Index(page);
        await CarregarGamificacao();
        return retorno;
    }

    public override async Task<IActionResult> IndexPaginado()
    {
        var retorno = await base.IndexPaginado();
        await CarregarGamificacao();
        return retorno;
    }

    private async Task CarregarGamificacao()
    {
        try
        {
            var resposta = await Servico.ObterGamificacao();
            ViewBag.Gamificacao = resposta?.Dados;
        }
        catch
        {
            ViewBag.Gamificacao = null;
        }
    }

    public override async Task<IActionResult> Detalhes(Guid id)
    {
        try
        {
            var resposta = await Servico.ObterPorId(id);
            var sonho = resposta?.Dados;

            if (sonho == null)
            {
                ViewBag.RetornoApi = resposta;
                return View(new SonhoViewModel());
            }

            var aportes = await _aporteServico.ObterPorSonho(id);
            ViewBag.Aportes = aportes?.Dados ?? new List<AporteSonhoViewModel>();

            //await CarregarGamificacao();

            return View(sonho);
        }
        catch (Exception ex)
        {
            ViewBag.RetornoApi = new RespostaServico<Exception>(ex, ex.Message);
            return View(new SonhoViewModel());
        }
    }

    [HttpPost]
    public async Task<IActionResult> Aportar(AporteSonhoViewModel item)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var invalido = new RespostaServico<bool>(false, "Informe um valor de aporte maior que zero.")
                {
                    BemSucedido = false
                };
                TempData["RetornoApi"] = JObject.Parse(invalido.ToJson()).ToString();
            }
            else
            {
                item.Id = Guid.Empty;
                var resposta = await _aporteServico.Incluir(item);
                var json = JObject.Parse(resposta.ToJson());
                json.Property("Dados")?.Remove();
                TempData["RetornoApi"] = json.ToString();
            }
        }
        catch (Exception ex)
        {
            var resposta = new RespostaServico<Exception>(ex, ex.Message);
            var json = JObject.Parse(resposta.ToJson());
            json.Property("Dados")?.Remove();
            TempData["RetornoApi"] = json.ToString();
        }

        return RedirectToAction(nameof(Detalhes), new { id = item.SonhoId });
    }

    [HttpPost]
    public async Task<IActionResult> RemoverAporte(Guid id, Guid sonhoId)
    {
        try
        {
            var resposta = await _aporteServico.Deletar(id);
            var json = JObject.Parse(resposta.ToJson());
            json.Property("Dados")?.Remove();
            TempData["RetornoApi"] = json.ToString();
        }
        catch (Exception ex)
        {
            var resposta = new RespostaServico<Exception>(ex, ex.Message);
            var json = JObject.Parse(resposta.ToJson());
            json.Property("Dados")?.Remove();
            TempData["RetornoApi"] = json.ToString();
        }

        return RedirectToAction(nameof(Detalhes), new { id = sonhoId });
    }
}
