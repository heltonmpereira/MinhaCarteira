using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dhani.Utilitarios.Filtro;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Entidade;
using MinhaCarteira.Definicao.Interface.Servico;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;
using MinhaCarteira.Definicao.Modelo;
using MinhaCarteira.Servico.Helper;

namespace MinhaCarteira.Servico.Servico;

public class HomeServico(
    IPessoaServico pessoaServico,
    ICategoriaServico categoriaServico,
    IAgendamentoServico agendamentoServico,
    IContaBancariaServico contaBancariaServico,
    IDashboardMonitorServico dashboardMonitorServico,
    IMovimentoBancarioServico movimentoBancarioServico,
    ICentroClassificacaoServico centroClassificacaoServico)
    : IHomeServico
{
    public async Task<IRespostaPaginadaServico<DashboardMonitor>> ObterDashboardMonitores(ICriterio criterio, string mesAno)
    {
        var monitores = await DashboardMonitorHelper.ObterMonitoresDashbaord(
            dashboardMonitorServico,
            movimentoBancarioServico,
            criterio,
            mesAno);

        var resposta = new RespostaPaginadaServico<DashboardMonitor>(monitores);
        return resposta;
    }

    public async Task<IRespostaPaginadaServico<DashboardResumo>> ObterDashboardResumo(ICriterio criterio, string mesAno)
    {
        var resumo = await DashboardMonitorHelper.ObterResumo(
            agendamentoServico,
            contaBancariaServico,
            movimentoBancarioServico,
            criterio,
            mesAno);

        var resposta = new RespostaPaginadaServico<DashboardResumo>([resumo]);
        return resposta;
    }

    private const int ITENS_POR_MODULO = 50;
    private static ICriterio CriarCriterioBusca(string termo, string campoOrdenacao, params string[] camposBusca)
    {
        var filtroBusca = camposBusca
            .Select(campo => new FiltroOpcao()
            {
                NomePropriedade = campo,
                Operador = TipoOperadorBusca.Contem,
                Valor = termo,
                RelacaoOutrosFiltros = TipoOperadorLogico.Or
            })
            .ToList();

        var criterio = new FiltroBase()
        {
            Pagina = 1,
            ItensPorPagina = ITENS_POR_MODULO,
            Ordenacao = campoOrdenacao,
            AdicionarIncludes = false
        };

        criterio.AdicionarGrupo(new GrupoFiltro("Busca", filtroBusca)
        {
            RelacaoEntreFiltros = TipoOperadorLogico.Or,
            RelacaoOutrosGrupos = TipoOperadorLogico.And
        });

        criterio.AdicionarGrupo(new GrupoFiltro("Deletados",
        [
            new FiltroOpcao()
            {
                NomePropriedade = "Deletado",
                Operador = TipoOperadorBusca.Igual,
                Valor = false,
                RelacaoOutrosFiltros = TipoOperadorLogico.And
            }
        ])
        {
            RelacaoOutrosGrupos = TipoOperadorLogico.And
        });

        return criterio;
    }
    private static void AdicionarResultados<T, TPK>(
        List<ItemBuscaGlobal<TPK>> resultados, 
        IList<T> itens, 
        string modulo, 
        string controlador,
        Func<T, string> obterTitulo,
        Func<T, string> obterDescricao,
        string area = "")
        where T: IEntidade<TPK>
    {
        if (itens is null) return;

        resultados.AddRange(itens.Select(item => new ItemBuscaGlobal<TPK>
        {
            Id = item.Id,
            Modulo = modulo,
            Titulo = obterTitulo(item),
            Descricao = obterDescricao(item),
            Controlador = controlador,
            Area = area
        }));
    }

    public async Task<IRespostaPaginadaServico<ItemBuscaGlobal<Guid>>> BuscaGlobal(string termo)
    {
        var resultados = new List<ItemBuscaGlobal<Guid>>();

        if (string.IsNullOrWhiteSpace(termo))
            return new RespostaPaginadaServico<ItemBuscaGlobal<Guid>>(resultados);

        termo = termo.Trim();

        // Busca por agendamentos
        var agendamentos = await agendamentoServico.Navegar(
            CriarCriterioBusca(
                termo,
                nameof(Agendamento.Descricao),
                nameof(Agendamento.Descricao), nameof(Agendamento.Observacao)
            )
        );
        AdicionarResultados(resultados, agendamentos.Dados, nameof(Agendamento), nameof(Agendamento),
            s => s.Descricao, s => s.Observacao);

        // Busca por movimentos
        var movimentos = await movimentoBancarioServico.Navegar(
            CriarCriterioBusca(
                termo,
                nameof(MovimentoBancario.Descricao),
                nameof(MovimentoBancario.Descricao), nameof(MovimentoBancario.Observacao)
            )
        );
        AdicionarResultados(resultados, movimentos.Dados, nameof(MovimentoBancario), nameof(MovimentoBancario),
            s => s.Descricao, s => s.Observacao);

        // Busca por contas bancarias
        var contas = await contaBancariaServico.Navegar(
            CriarCriterioBusca(
                termo,
                nameof(ContaBancaria.Nome),
                nameof(ContaBancaria.Nome)
            )
        );
        AdicionarResultados(resultados, contas.Dados, nameof(ContaBancaria), nameof(ContaBancaria), 
            s => s.Nome, s => s.Nome);

        // Busca por pessoas
        var pessoas = await pessoaServico.Navegar(
            CriarCriterioBusca(
                termo,
                nameof(Pessoa.Nome),
                nameof(Pessoa.Nome)
            )
        );
        AdicionarResultados(resultados, pessoas.Dados, nameof(Pessoa), nameof(Pessoa),
            s => s.Nome, s => s.Nome);

        // Busca por categorias
        var categoria = await categoriaServico.Navegar(
            CriarCriterioBusca(
                termo,
                nameof(Categoria.Nome),
                nameof(Categoria.Nome), nameof(Categoria.Caminho)
            )
        );
        AdicionarResultados(resultados, categoria.Dados, nameof(Categoria), "CategoriaPessoalController",
            s => s.Nome, s => s.Nome);

        // Busca por centros de classificação
        var centroClassificacao = await centroClassificacaoServico.Navegar(
            CriarCriterioBusca(
                termo,
                nameof(CentroClassificacao.Nome),
                nameof(CentroClassificacao.Nome)
            )
        );
        AdicionarResultados(resultados, centroClassificacao.Dados, nameof(CentroClassificacao), nameof(CentroClassificacao),
            s => s.Nome, s => s.Nome);

        // Busca por monitores
        var monitores = await dashboardMonitorServico.Navegar(
            CriarCriterioBusca(
                termo,
                nameof(DashboardMonitor.Titulo),
                nameof(DashboardMonitor.Titulo), "Agendamento.Descricao"
            )
        );
        AdicionarResultados(resultados, monitores.Dados, nameof(DashboardMonitor), nameof(DashboardMonitor),
            s => s.Titulo, s => s.Titulo);


        //TODO: adicionar busca por usuarios, papel, instituicao financeira

        return new RespostaPaginadaServico<ItemBuscaGlobal<Guid>>(resultados);
    }

}