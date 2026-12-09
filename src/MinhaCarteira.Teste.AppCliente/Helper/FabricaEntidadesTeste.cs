using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace MinhaCarteira.Teste.AppCliente.Helper;

/// <summary>
/// Cria as entidades-base (centro de classificação, categoria, pessoa, conta bancária, sonho e
/// agendamento) através do próprio AppCliente, devolvendo os identificadores reais usados pelos
/// testes das entidades que dependem delas (movimento bancário, transferência, monitores, parcelas).
/// </summary>
public static class FabricaEntidadesTeste
{
    /// <summary>Instituição financeira semeada pelo sistema (Itaú), usada nas contas de teste.</summary>
    public static readonly Guid InstituicaoFinanceiraItau =
        Guid.Parse("7e0a9205-f672-11ed-9ae1-0fc4e648d876");

    /// <summary>Sufixo curto e único para nomear registros criados nos testes.</summary>
    public static string Sufixo() => Guid.NewGuid().ToString("N")[..6];

    public static async Task<Guid> CriarCentroClassificacaoAsync(this ClienteWeb web, string nome)
    {
        await web.IncluirAsync("CentroClassificacao", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["EhReceita"] = "true",
            ["EhDespesa"] = "true"
        });

        return (await web.ObterPorNomeAsync("CentroClassificacao", nome))!.Val;
    }

    public static async Task<Guid> CriarCategoriaAsync(this ClienteWeb web, string nome)
    {
        await web.IncluirAsync("CategoriaPessoal", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["Icone.Nome"] = string.Empty
        });

        return (await web.ObterPorNomeAsync("CategoriaPessoal", nome))!.Val;
    }

    public static async Task<Guid> CriarPessoaAsync(this ClienteWeb web, string nome)
    {
        await web.IncluirAsync("Pessoa", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["EhCliente"] = "true"
        });

        return (await web.ObterPorNomeAsync("Pessoa", nome))!.Val;
    }

    public static async Task<Guid> CriarContaBancariaAsync(this ClienteWeb web, string nome)
    {
        await web.IncluirAsync("ContaBancaria", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["InstituicaoFinanceiraId"] = InstituicaoFinanceiraItau.ToString(),
            ["DataSaldoInicial"] = DateTime.Today.ToString("yyyy-MM-dd"),
            ["ValorSaldoInicial"] = "0"
        });

        return (await web.ObterPorNomeAsync("ContaBancaria", nome))!.Val;
    }

    public static async Task<Guid> CriarSonhoAsync(this ClienteWeb web, string nome, decimal valorAlvo = 1000m)
    {
        await web.IncluirAsync("Sonho", new Dictionary<string, string>
        {
            ["Nome"] = nome,
            ["ValorAlvo"] = valorAlvo.ToString(CultureInfo.InvariantCulture)
        });

        return (await web.ObterPorNomeAsync("Sonho", nome))!.Val;
    }

    public static async Task<Guid> CriarAgendamentoAsync(
        this ClienteWeb web,
        string descricao,
        Guid categoriaId,
        Guid centroClassificacaoId,
        Guid contaBancariaId)
    {
        await web.IncluirAsync("Agendamento", new Dictionary<string, string>
        {
            ["Descricao"] = descricao,
            ["Tipo"] = "Debito",
            ["DataInicial"] = DateTime.Today.ToString("yyyy-MM-dd"),
            ["Valor"] = "100",
            ["QuantidadeParcelas"] = "1",
            ["Intervalo"] = "1",
            ["TipoParcelas"] = "Unica",
            ["TipoRecorrencia"] = "Mensal",
            ["CategoriaId"] = categoriaId.ToString(),
            ["CentroClassificacaoId"] = centroClassificacaoId.ToString(),
            ["ContaBancariaId"] = contaBancariaId.ToString()
        });

        return (await web.ObterPorNomeAsync("Agendamento", descricao))!.Val;
    }
}
