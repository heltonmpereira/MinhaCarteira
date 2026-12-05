using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Interface.Servico;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;
using MinhaCarteira.Definicao.Modelo;
using MinhaCarteira.Servico.Servico.Base;

namespace MinhaCarteira.Servico.Servico;

public class AporteSonhoServico(
    IAporteSonhoRepositorio repositorio,
    ISonhoRepositorio sonhoRepositorio)
    : BaseServico<AporteSonho, Guid, IAporteSonhoRepositorio>(repositorio), IAporteSonhoServico
{
    public async Task<IRespostaServico<IList<AporteSonho>>> ObterPorSonho(Guid sonhoId)
    {
        var itens = await Repositorio.ObterPorSonho(sonhoId).ConfigureAwait(false);
        return new RespostaServico<IList<AporteSonho>>(itens)
        {
            BemSucedido = itens != null,
            Mensagem = itens != null
                ? "Aportes localizados com sucesso."
                : "Nenhum aporte localizado."
        };
    }

    public override async Task<IRespostaServico<AporteSonho>> Incluir(AporteSonho item)
    {
        var retorno = await base.Incluir(item).ConfigureAwait(false);

        if (retorno.BemSucedido)
            await AtualizarValorAportado(item.SonhoId).ConfigureAwait(false);

        return retorno;
    }

    public override async Task<IRespostaServico<AporteSonho>> Alterar(AporteSonho item)
    {
        var retorno = await base.Alterar(item).ConfigureAwait(false);

        if (retorno.BemSucedido)
            await AtualizarValorAportado(item.SonhoId).ConfigureAwait(false);

        return retorno;
    }

    public override async Task<IRespostaServico<int>> Deletar(Guid id)
    {
        var item = await Repositorio.ObterPorId(id).ConfigureAwait(false);
        var retorno = await base.Deletar(id).ConfigureAwait(false);

        if (retorno.BemSucedido && item != null)
            await AtualizarValorAportado(item.SonhoId).ConfigureAwait(false);

        return retorno;
    }

    private async Task AtualizarValorAportado(Guid sonhoId)
    {
        var total = await Repositorio.SomarPorSonho(sonhoId).ConfigureAwait(false);
        await sonhoRepositorio.AtualizarValorAportado(sonhoId, total).ConfigureAwait(false);
    }
}
