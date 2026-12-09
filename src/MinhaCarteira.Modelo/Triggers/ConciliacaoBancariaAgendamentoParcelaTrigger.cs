using System;
using System.Threading.Tasks;
using EntityFrameworkCore.Triggered;
using Microsoft.EntityFrameworkCore;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Modelo.Data;

namespace MinhaCarteira.Modelo.Triggers;

public class ConciliacaoBancariaAgendamentoParcelaTrigger(IDbContext dbContext)
    : IAfterSaveTrigger<ConciliacaoBancariaAgendamentoParcela>,
        IBeforeSaveTrigger<ConciliacaoBancariaAgendamentoParcela>
{
    private async Task<AgendamentoParcela> ObterPorId(ConciliacaoBancariaAgendamentoParcela item)
    {
        if (dbContext == null) return null;
        var itemDb = await dbContext.AgendamentoParcelas
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == item.AgendamentoParcelaId);

        dbContext.ChangeTracker.Clear();

        return itemDb;
    }

    private Task AlterarFilho(AgendamentoParcela item, Guid? id)
    {
        item.ConciliacaoBancariaAgendamentoParcelaId = id;
        dbContext.Entry(item).Property(p => p.ConciliacaoBancariaAgendamentoParcelaId).IsModified = true;
        return Task.CompletedTask;
    }

    void IAfterSaveTrigger<ConciliacaoBancariaAgendamentoParcela>.AfterSave(ITriggerContext<ConciliacaoBancariaAgendamentoParcela> context)
    {
        if (dbContext == null) return;
        if (context.ChangeType != ChangeType.Added) return;

        var itemDb = Task.Run(() => ObterPorId(context.Entity)).GetAwaiter().GetResult();
        Task.Run(() => AlterarFilho(itemDb, context.Entity.Id)).GetAwaiter().GetResult();
        Task.Run(() => dbContext.SaveChangesAsync()).GetAwaiter().GetResult();
    }

    void IBeforeSaveTrigger<ConciliacaoBancariaAgendamentoParcela>.BeforeSave(ITriggerContext<ConciliacaoBancariaAgendamentoParcela> context)
    {
        if (dbContext == null) return;
        if (context.ChangeType != ChangeType.Deleted) return;

        var itemDb = Task.Run(() => ObterPorId(context.Entity)).GetAwaiter().GetResult();
        Task.Run(() => AlterarFilho(itemDb, null)).GetAwaiter().GetResult();
    }
}