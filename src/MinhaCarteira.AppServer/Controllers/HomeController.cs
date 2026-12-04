using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppServer.Controllers.Base;
using MinhaCarteira.Definicao.Interface.Servico;

namespace MinhaCarteira.AppServer.Controllers;

public class HomeController(IHomeServico servico, IHttpContextAccessor httpContextAccessor)
    : PadraoApiController<IHomeServico>(servico, httpContextAccessor)
{
    [HttpPost("obter-dashboard-monitores")]
    public async Task<IActionResult> ObterDashboardMonitores(string mesAno) =>
        await Servico.ObterDashboardMonitores(ObterFiltroInicial(null), mesAno).ToPagedResult();

    [HttpPost("obter-dashboard-resumo")]
    public async Task<IActionResult> ObterDashboardResumo(string mesAno) =>
        await Servico.ObterDashboardResumo(ObterFiltroInicial(null), mesAno).ToPagedResult();

    [HttpPost("buscar-global")]
    public async Task<IActionResult> BuscaGlobal(string termo) =>
        await Servico.BuscaGlobal(termo).ToPagedResult();
}
