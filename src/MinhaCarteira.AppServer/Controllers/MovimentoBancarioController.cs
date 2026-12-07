using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppServer.Controllers.Base;
using MinhaCarteira.AppServer.Helper;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico;
using MinhaCarteira.Definicao.Modelo;

namespace MinhaCarteira.AppServer.Controllers;

public class MovimentoBancarioController(IMovimentoBancarioServico servico, IHttpContextAccessor httpContextAccessor)
    : BaseApiController<MovimentoBancario, Guid, IMovimentoBancarioServico, IMovimentoBancarioRepositorio>(servico,
        httpContextAccessor)
{
    [HttpPost("transferir")]
    public async Task<IActionResult> Transferir(MovimentoBancarioTransferencia item)
    {
        AtribuirItemAoUsuarioLogado(item);
        return await Servico.Transferir(item).ToResult();
    }

    [Route("conciliar-movimento")]
    [HttpPost]
    [ValidarPosse]
    public async Task<IActionResult> ConciliarMovimento(Guid idMovimento, string idParcelas) =>
        await Servico.ConciliarMovimento(new Guid(IdUsuarioLogado), new Guid(IdOrganizacaoUsuarioLogado), idMovimento, idParcelas).ToResult();

    [Route("remover-transferencia-bancaria")]
    [HttpPost]
    [ValidarPosse]
    public async Task<IActionResult> RemoverTransferenciaBancaria(Guid id, Guid transferenciaId) =>
        await Servico.RemoverTransferenciaBancaria(id, transferenciaId).ToResult();
}
