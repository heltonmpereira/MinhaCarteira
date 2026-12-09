using System.Threading.Tasks;
using EntityFrameworkCore.Triggered;
using Microsoft.EntityFrameworkCore;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Modelo.Data;

namespace MinhaCarteira.Modelo.Triggers;

public class MovimentoBancarioTrigger(IDbContext dbContext)
    : IBeforeSaveTrigger<MovimentoBancario>, IAfterSaveTrigger<MovimentoBancario>
{
    void IAfterSaveTrigger<MovimentoBancario>.AfterSave(ITriggerContext<MovimentoBancario> context)
    {
        if (context.ChangeType == ChangeType.Deleted) return;

        ContaBancaria conta = Task
            .Run(() => dbContext.ContasBancarias.FindAsync(context.Entity.ContaBancariaId))
            .GetAwaiter()
            .GetResult()
            .Result;
        if (conta == null || conta.DataSaldoInicial > context.Entity.DataMovimento) return;

        dbContext.ContasBancarias.Attach(conta);
        conta.ValorSaldoAtual += context.Entity.ValorReal;
        dbContext.ContasBancarias.Entry(conta).Property(p => p.ValorSaldoAtual).IsModified = true;
        Task.Run(() => dbContext.SaveChangesAsync()).GetAwaiter().GetResult();
    }

    void IBeforeSaveTrigger<MovimentoBancario>.BeforeSave(ITriggerContext<MovimentoBancario> context)
    {
        if (context.ChangeType == ChangeType.Added) return;

        var itemDb = Task.Run(() => dbContext.MovimentosBancarios
            .AsNoTracking()
            .SingleOrDefaultAsync(s => s.Id == context.Entity.Id)).GetAwaiter().GetResult();

        var conta = Task
            .Run(() => dbContext.ContasBancarias.FindAsync(context.Entity.ContaBancariaId))
            .GetAwaiter()
            .GetResult()
            .Result;
        if (conta.DataSaldoInicial > context.Entity.DataMovimento) return;

        if (itemDb == null)
            return;

        conta.ValorSaldoAtual += itemDb.ValorReal * -1;
        dbContext.ContasBancarias.Entry(conta).Property(p => p.ValorSaldoAtual).IsModified = true;
    }
}