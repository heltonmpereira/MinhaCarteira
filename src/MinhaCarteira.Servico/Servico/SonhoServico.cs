using System;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;
using MinhaCarteira.Definicao.Modelo;
using MinhaCarteira.Servico.Helper;
using MinhaCarteira.Servico.Servico.Base;

namespace MinhaCarteira.Servico.Servico;

public class SonhoServico(
    ISonhoRepositorio repositorio,
    IAporteSonhoRepositorio aporteRepositorio)
    : BaseServico<Sonho, Guid, ISonhoRepositorio>(repositorio), ISonhoServico
{
    public async Task<IRespostaServico<SonhoGamificacao>> ObterGamificacao()
    {
        var sonhos = await Repositorio.ObterTodos().ConfigureAwait(false);
        var aportes = await aporteRepositorio.ObterTodos().ConfigureAwait(false);

        var dados = GamificacaoSonhoHelper.Calcular(sonhos, aportes, DateTime.Today);

        return new RespostaServico<SonhoGamificacao>(dados)
        {
            BemSucedido = true,
            Mensagem = "Gamificação calculada com sucesso."
        };
    }
}
