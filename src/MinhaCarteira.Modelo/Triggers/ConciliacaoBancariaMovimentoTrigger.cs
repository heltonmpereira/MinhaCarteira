using System;
using System.Threading.Tasks;
using EntityFrameworkCore.Triggered;
using Microsoft.EntityFrameworkCore;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Modelo.Data;

namespace MinhaCarteira.Modelo.Triggers;

public class ConciliacaoBancariaMovimentoTrigger(IDbContext dbContext)
    : IAfterSaveTrigger<ConciliacaoBancariaMovimento>, IBeforeSaveTrigger<ConciliacaoBancariaMovimento>
{
    private async Task<MovimentoBancario> ObterPorId(ConciliacaoBancariaMovimento item)
    {
        if (dbContext == null) return null;
        var itemDb = await dbContext.MovimentosBancarios
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == item.MovimentoBancarioId);

        dbContext.ChangeTracker.Clear();

        return itemDb;
    }

    private Task AlterarFilho(MovimentoBancario item, Guid? id)
    {
        item.ConciliacaoBancariaMovimentoId = id;
        dbContext.Entry(item).Property(p => p.ConciliacaoBancariaMovimentoId).IsModified = true;
        return Task.CompletedTask;
    }

    void IAfterSaveTrigger<ConciliacaoBancariaMovimento>.AfterSave(ITriggerContext<ConciliacaoBancariaMovimento> context)
    {
        if (dbContext == null) return;
        if (context.ChangeType != ChangeType.Added) return;

        var itemDb = Task.Run(() => ObterPorId(context.Entity)).GetAwaiter().GetResult();
        Task.Run(() => AlterarFilho(itemDb, context.Entity.Id)).GetAwaiter().GetResult();
        Task.Run(() => dbContext.SaveChangesAsync()).GetAwaiter().GetResult();
    }

    void IBeforeSaveTrigger<ConciliacaoBancariaMovimento>.BeforeSave(ITriggerContext<ConciliacaoBancariaMovimento> context)
    {
        if (dbContext == null) return;
        if (context.ChangeType != ChangeType.Deleted) return;

        var itemDb = Task.Run(() => ObterPorId(context.Entity)).GetAwaiter().GetResult();
        Task.Run(() => AlterarFilho(itemDb, null)).GetAwaiter().GetResult();
    }
}