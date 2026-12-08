using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppServer.Controllers.Base;
using MinhaCarteira.AppServer.Model;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico;
using MinhaCarteira.Servico.Helper;

namespace MinhaCarteira.AppServer.Controllers;

[Authorize(Roles = "superadmin,admin")]
public class UsuarioController(IUsuarioServico servico, IHttpContextAccessor httpContextAccessor)
    : BaseApiController<Usuario, Guid, IUsuarioServico, IUsuarioRepositorio>(servico, httpContextAccessor)
{
    protected override string PropriedadeValidacaoPosse => "OrganizacaoId";
    protected override string IdValidacaoPosse => IdOrganizacaoUsuarioLogado;
    protected override TipoFiltroRegistroEnum FiltroRegistros { get; set; } = TipoFiltroRegistroEnum.FiltrarPorOrganizacaoLogada;

    public override Task<IActionResult> Incluir(Usuario item)
    {
        // Usuários criados por administradores de organização pertencem à organização do usuário logado.
        if (!UsuarioEhSuperAdmin && Guid.TryParse(IdOrganizacaoUsuarioLogado, out var organizacaoId))
            item.OrganizacaoId = organizacaoId;

        item.PasswordHash = item.PasswordHash.CriptografarTexto();
        return base.Incluir(item);
    }
}