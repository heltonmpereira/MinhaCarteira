using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppCliente.Controllers.Base;
using MinhaCarteira.AppCliente.Models.Interface;
using MinhaCarteira.AppCliente.ViewModel.Base;
using MinhaCarteira.AppCliente.Refit.Base;

namespace MinhaCarteira.AppCliente.Areas.Admin.Controllers.Base;

//[Authorize(Roles = "admin,usuariologado")] 
[Area("Admin")]
public abstract class BaseAdminController<T, TPK, TServico>(TServico servico, IHttpContextAccessor httpContextAccessor)
    : BaseController<T, TPK, TServico>(servico, httpContextAccessor)
    where T : BaseViewModel, IEntidade<TPK>, new()
    where TServico : IBaseLeituraRefit<T, TPK>
{
    [Authorize(Roles = "superadmin,admin")]
    public override Task<IActionResult> Index(int page = 1)
    {
        return base.Index(page);
    }
    [Authorize(Roles = "superadmin,admin")]
    public override ActionResult IndexFiltrado(CriterioViewModel model)
    {
        return base.IndexFiltrado(model);
    }
    [Authorize(Roles = "superadmin,admin")]
    public override Task<IActionResult> IndexPaginado()
    {
        return base.IndexPaginado();
    }

    [Authorize(Roles = "superadmin,admin")]
    public override Task<IActionResult> Alterar(TPK id)
    {
        return base.Alterar(id);
    }
    [Authorize(Roles = "superadmin,admin")]
    public override Task<IActionResult> Alterar(T item)
    {
        return base.Alterar(item);
    }

    [Authorize(Roles = "superadmin,admin")]
    public override Task<IActionResult> Incluir()
    {
        return base.Incluir();
    }
    [Authorize(Roles = "superadmin,admin")]
    public override Task<IActionResult> Incluir(T item)
    {
        return base.Incluir(item);
    }

    [Authorize(Roles = "superadmin,admin")]
    public override Task<IActionResult> Deletar(T item)
    {
        return base.Deletar(item);
    }
    [Authorize(Roles = "superadmin,admin")]
    public override Task<IActionResult> Deletar(TPK id)
    {
        return base.Deletar(id);
    }

    [Authorize(Roles = "usuariologado")]
    [HttpGet]
    public override Task<JsonResult> ObterTodos(string prefix)
    {
        return base.ObterTodos(prefix);
    }
}