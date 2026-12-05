using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio.Base;

namespace MinhaCarteira.Definicao.Interface.Repositorio;

public interface IAporteSonhoRepositorio : IRepositorio<AporteSonho, Guid>
{
    Task<decimal> SomarPorSonho(Guid sonhoId);
    Task<IList<Guid>> ObterSonhoIds(Guid[] aporteIds);
    Task<IList<AporteSonho>> ObterPorSonho(Guid sonhoId);
    Task<IList<AporteSonho>> ObterTodos();
}
