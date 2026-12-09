using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EntityFrameworkCore.Triggered;
using Microsoft.EntityFrameworkCore;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Modelo.Data;

namespace MinhaCarteira.Modelo.Triggers;

public class CategoriaTrigger(IDbContext dbContext) : IAfterSaveTrigger<Categoria>
{
    private async Task<Categoria> ObterCategoria(Guid categoriaId)
    {
        var categDb = await dbContext.Categorias
            .AsNoTracking()
            .SingleOrDefaultAsync(s => s.Id == categoriaId);

        if (categDb.CategoriaPaiId != null)
            categDb.CategoriaPai = await ObterCategoria((Guid)categDb.CategoriaPaiId);

        return categDb;
    }

    void IAfterSaveTrigger<Categoria>.AfterSave(ITriggerContext<Categoria> context)
    {
        if (context.ChangeType == ChangeType.Deleted) return;

        var categsAlteradas = new List<Categoria>();
        var categsDb = Task
            .Run(() => dbContext.Categorias.AsNoTracking().ToListAsync())
            .GetAwaiter()
            .GetResult(); 

        foreach (var item in categsDb)
        {
            var categ = Task.Run(() => ObterCategoria(item.Id)).GetAwaiter().GetResult();
            if (categ.CaminhoRecursivo == item.Caminho) continue;

            item.Caminho = categ.CaminhoRecursivo;
            categsAlteradas.Add(item);
        }

        if (categsAlteradas.Count != 0)
        {
            dbContext.ChangeTracker.Clear();
            categsAlteradas.ForEach(f => dbContext.Entry(f).Property(p => p.Caminho).IsModified = true);
            Task.Run(() => dbContext.SaveChangesAsync()).GetAwaiter().GetResult();
        }
    }
}