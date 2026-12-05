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

public class SonhoController(ISonhoServico servico, IHttpContextAccessor httpContextAccessor)
    : BaseApiController<Sonho, Guid, ISonhoServico, ISonhoRepositorio>(servico, httpContextAccessor)
{
    [HttpGet("gamificacao")]
    public async Task<IActionResult> ObterGamificacao() =>
        await Servico.ObterGamificacao().ToResult();
}
