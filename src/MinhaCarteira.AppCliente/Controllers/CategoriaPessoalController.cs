using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppCliente.Controllers.Base;
using MinhaCarteira.AppCliente.Refit;
using MinhaCarteira.AppCliente.ViewModel;

namespace MinhaCarteira.AppCliente.Controllers;

public class CategoriaPessoalController(ICategoriaRefit servico, IHttpContextAccessor httpContextAccessor)
    : BaseController<CategoriaViewModel, Guid, ICategoriaRefit>(servico, httpContextAccessor)
{
    protected override string OrdenacaoPadrao { get; set; } = "Caminho";
    protected override string COLUNA_NOME_OBTER_TODOS { get; set; } = "Caminho";
    protected override string COLUNA_ICONE_OBTER_TODOS { get; set; } = "Icone.Conteudo";
    protected override string COLUNA_ICONE_MIME_OBTER_TODOS { get; set; } = "Icone.MimeType";

    protected override CategoriaViewModel ExecutarAntesSalvar(CategoriaViewModel item)
    {
        item.ProprietarioId = IdUsuarioLogado;
        item.CriadoPorUsuarioId = IdUsuarioLogado;
        item.OrganizacaoId = IdOrganizacaoUsuarioLogado;

        if (!(item.Icone.IconeForm?.Length > 0))
            return item;

        using var ms = new MemoryStream();
        item.Icone.IconeForm.CopyTo(ms);
        var fileBytes = ms.ToArray();
        item.Icone.ProprietarioId = IdUsuarioLogado;
        item.Icone.CriadoPorUsuarioId = IdUsuarioLogado;
        item.Icone.OrganizacaoId = IdOrganizacaoUsuarioLogado;
        item.Icone.Nome = item.Icone.IconeForm.FileName;
        item.Icone.Conteudo = Convert.ToBase64String(fileBytes);
        item.Icone.Extensao = Path.GetExtension(item.Icone.IconeForm.FileName);

        return item;
    }

    private IActionResult ValidarProprietarioCategoria(IActionResult action)
    {
        if (action is not ViewResult result) return action;

        var item = result.Model as CategoriaViewModel;
        var resultado = item?.ProprietarioId == IdUsuarioLogado 
                     && item?.OrganizacaoId == IdOrganizacaoUsuarioLogado;

        return resultado
            ? action
            : View(new CategoriaViewModel());
    }

    public override async Task<IActionResult> Deletar(Guid id)
    {
        return ValidarProprietarioCategoria(await base.Deletar(id));
    }
}
