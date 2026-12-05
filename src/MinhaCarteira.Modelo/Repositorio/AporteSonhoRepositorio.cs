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

public class AporteSonhoRepositorio(IDbContext contexto)
    : BaseRepositorio<AporteSonho, Guid>(contexto), IAporteSonhoRepositorio
{
    public async Task<decimal> SomarPorSonho(Guid sonhoId)
    {
        var consulta = AplicarFiltroProprietarioAtual(
            Tabela.AsNoTracking().Where(w => w.SonhoId == sonhoId && !w.Deletado));

        return await consulta
            .SumAsync(s => (decimal?)s.Valor)
            .ConfigureAwait(false) ?? 0m;
    }

    public async Task<IList<Guid>> ObterSonhoIds(Guid[] aporteIds)
    {
        var consulta = AplicarFiltroProprietarioAtual(
            Tabela.AsNoTracking().Where(w => aporteIds.Contains(w.Id)));

        return await consulta
            .Select(s => s.SonhoId)
            .Distinct()
            .ToListAsync()
            .ConfigureAwait(false);
    }

    public async Task<IList<AporteSonho>> ObterPorSonho(Guid sonhoId)
    {
        var consulta = AplicarFiltroProprietarioAtual(
            Tabela.AsNoTracking().Where(w => w.SonhoId == sonhoId && !w.Deletado));

        return await consulta
            .OrderByDescending(o => o.Data)
            .ThenByDescending(o => o.DataCriacao)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    public async Task<IList<AporteSonho>> ObterTodos()
    {
        var consulta = AplicarFiltroProprietarioAtual(
            Tabela.AsNoTracking().Where(w => !w.Deletado));

        return await consulta
            .OrderByDescending(o => o.Data)
            .ThenByDescending(o => o.DataCriacao)
            .ToListAsync()
            .ConfigureAwait(false);
    }
}
