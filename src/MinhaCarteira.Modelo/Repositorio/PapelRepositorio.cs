using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Modelo.Data;
using MinhaCarteira.Modelo.Repositorio.Base;

namespace MinhaCarteira.Modelo.Repositorio;

public class PapelRepositorio(IDbContext contexto) : BaseRepositorio<Papel, Guid>(contexto), IPapelRepositorio
{
    public async Task<Papel> AtualizarUsuarios(Guid id, Guid[] idsUsuario)
    {
        var itemDb = await ObterPorId(id);
        var organizacaoId = Contexto.ProprietarioAtualId;

        var usuariosDaOrganizacao = itemDb.Usuarios
            .Where(w => w.OrganizacaoId == organizacaoId)
            .ToList();

        var itensRemovidos = new List<UsuarioPapel>();
        var itensAdicionados = new List<UsuarioPapel>();

        foreach (var userPapel in usuariosDaOrganizacao)
            if (!idsUsuario.Contains(userPapel.UsuarioId))
                itensRemovidos.Add(userPapel);

        foreach (var idUsuario in idsUsuario.Distinct())
            if (!usuariosDaOrganizacao.Any(a => a.UsuarioId == idUsuario))
                itensAdicionados.Add(new UsuarioPapel()
                {
                    PapelId = id,
                    UsuarioId = idUsuario,
                    OrganizacaoId = organizacaoId
                });

        var tabPapeis = Contexto.Set<UsuarioPapel>();
        tabPapeis.RemoveRange(itensRemovidos);
        await tabPapeis.AddRangeAsync(itensAdicionados);

        await Contexto.SaveChangesAsync();

        return itemDb;
    }

    protected override IQueryable<Papel> AdicionarIncludes(IQueryable<Papel> source, params object[] args)
    {
        return source
            .Include(i => i.Usuarios)
                .ThenInclude(ti => ti.Usuario);
    }
}