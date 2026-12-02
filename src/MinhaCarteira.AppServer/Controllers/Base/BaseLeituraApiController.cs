using System;
using System.Threading.Tasks;
using Dhani.Utilitarios.Filtro;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppServer.Helper;
using MinhaCarteira.AppServer.Model;
using MinhaCarteira.Definicao.Interface.Entidade;
using MinhaCarteira.Definicao.Interface.Servico.Base;

namespace MinhaCarteira.AppServer.Controllers.Base;

public abstract class BaseLeituraApiController<TEntidade, TPK, TServico>(TServico servico, IHttpContextAccessor httpContextAccessor)
    : PadraoApiController<TServico>(servico, httpContextAccessor), IValidacaoPosseController<TPK>
    where TEntidade : class, IEntidade<TPK>
    where TServico : IServicoLeitura<TEntidade, TPK>
{
    [HttpGet]
    public virtual async Task<IActionResult> Navegar(string criterioJson, bool exibirRegistrosDeletados = false)
    {
        var filtroInicial = ObterFiltroInicial(criterioJson);

        if (!exibirRegistrosDeletados)
        {
            var grupoRegistrosDeletados = new GrupoFiltro("Deletados", [
                new FiltroOpcao() {
                    NomePropriedade = "Deletado",
                    Valor = false,
                    Operador = TipoOperadorBusca.Igual,
                    RelacaoOutrosFiltros = TipoOperadorLogico.And
                }
            ])
            {
                RelacaoOutrosGrupos = TipoOperadorLogico.And
            };

            filtroInicial.AdicionarGrupo(grupoRegistrosDeletados);
        }

        return await Servico.Navegar(filtroInicial).ToPagedResult();
    }

    [HttpGet("{id}")]
    public virtual async Task<IActionResult> ObterPorId(TPK id)
    {
        var resposta = await Servico.ObterPorId(id, true).ToResult();
        return ConfrontarUsuarioLogadoEProprietario<TEntidade>(resposta);
    }

    [NonAction]
    public virtual async Task<IActionResult> RegistroPertenceAoUsuarioLogadoAsync(
        TPK id, 
        string caminhoPropriedade = null, 
        bool adicionarIncludes = false, 
        string nomeMetodo = "ObterPorId", 
        Type tipo = default)
    {
        var resposta = await Servico.ObterPorId(id, adicionarIncludes).ToResult();

        return ConfrontarUsuarioLogadoEProprietario(resposta, caminhoPropriedade, tipo);
    }

}