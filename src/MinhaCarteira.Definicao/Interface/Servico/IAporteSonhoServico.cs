using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico.Base;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;

namespace MinhaCarteira.Definicao.Interface.Servico;

public interface IAporteSonhoServico : IServico<AporteSonho, Guid, IAporteSonhoRepositorio>
{
    Task<IRespostaServico<IList<AporteSonho>>> ObterPorSonho(Guid sonhoId);
}
