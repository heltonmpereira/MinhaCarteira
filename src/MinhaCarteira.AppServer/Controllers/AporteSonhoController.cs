using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppServer.Controllers.Base;
using MinhaCarteira.AppServer.Helper;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico;

namespace MinhaCarteira.AppServer.Controllers;

public class AporteSonhoController(IAporteSonhoServico servico, IHttpContextAccessor httpContextAccessor)
    : BaseApiController<AporteSonho, Guid, IAporteSonhoServico, IAporteSonhoRepositorio>(servico, httpContextAccessor)
{
    [Route("por-sonho/{sonhoId:guid}")]
    [HttpGet]
    public async Task<IActionResult> ObterPorSonho(Guid sonhoId) =>
        await Servico.ObterPorSonho(sonhoId).ToResult();
}
