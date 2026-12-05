using System;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico.Base;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;
using MinhaCarteira.Definicao.Modelo;

namespace MinhaCarteira.Definicao.Interface.Servico;

public interface ISonhoServico : IServico<Sonho, Guid, ISonhoRepositorio>
{
    Task<IRespostaServico<SonhoGamificacao>> ObterGamificacao();
}
