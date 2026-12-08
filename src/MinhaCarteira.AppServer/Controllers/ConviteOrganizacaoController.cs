using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using MinhaCarteira.AppServer.Controllers.Base;
using MinhaCarteira.AppServer.Model;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico;

namespace MinhaCarteira.AppServer.Controllers;

[Authorize(Roles = "superadmin,admin")]
public class ConviteOrganizacaoController(IConviteOrganizacaoServico servico, IHttpContextAccessor httpContextAccessor)
    : BaseApiController<ConviteOrganizacao, Guid, IConviteOrganizacaoServico, IConviteOrganizacaoRepositorio>(servico, httpContextAccessor)
{
    protected override string PropriedadeValidacaoPosse => "OrganizacaoId";
    protected override string IdValidacaoPosse => IdOrganizacaoUsuarioLogado;
    protected override TipoFiltroRegistroEnum FiltroRegistros { get; set; } = TipoFiltroRegistroEnum.FiltrarPorOrganizacaoLogada;
}
