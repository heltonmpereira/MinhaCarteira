using System.Threading.Tasks;
using Dhani.Utilitarios.Filtro;
using MinhaCarteira.Definicao.Interface.Entidade;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;

namespace MinhaCarteira.Definicao.Interface.Servico.Base;

public interface IServicoLeitura<T, TPK>
    where T : class, IEntidade<TPK>
{
    Task<IRespostaPaginadaServico<T>> Navegar(ICriterio criterio);
    Task<IRespostaServico<T>> ObterPorId(TPK id, bool adicionarIncludes = true);
}
