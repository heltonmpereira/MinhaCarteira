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

public class SonhoRepositorio(IDbContext contexto)
    : BaseRepositorio<Sonho, Guid>(contexto), ISonhoRepositorio
{
    public async Task AtualizarValorAportado(Guid sonhoId, decimal valor)
    {
        var sonho = await Tabela
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == sonhoId)
            .ConfigureAwait(false);

        if (sonho == null)
            return;

        sonho.ValorAportado = valor;
        Tabela.Update(sonho);
        await Contexto.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task<IList<Sonho>> ObterTodos()
    {
        var consulta = AplicarFiltroProprietarioAtual(
            Tabela.AsNoTracking().Where(w => !w.Deletado));

        return await consulta
            .OrderBy(o => o.Nome)
            .ToListAsync()
            .ConfigureAwait(false);
    }
}
