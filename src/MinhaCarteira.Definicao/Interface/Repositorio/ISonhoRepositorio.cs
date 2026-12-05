using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio.Base;

namespace MinhaCarteira.Definicao.Interface.Repositorio;

public interface ISonhoRepositorio : IRepositorio<Sonho, Guid>
{
    Task AtualizarValorAportado(Guid sonhoId, decimal valor);
    Task<IList<Sonho>> ObterTodos();
}
