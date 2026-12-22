using System;

namespace MinhaCarteira.AppCliente.ViewModel.Relatorio.MovimentoBancarioPeriodo;

public class MovimentoBancarioPeriodoItemViewModel
{
    public Guid Id { get; set; }
    public DateTime Data { get; set; }
    public bool EhCredito { get; set; }
    public string Descricao { get; set; }
    public string ContaBancariaNome { get; set; }
    public string CategoriaNome { get; set; }
    public string CategoriaPaiNome { get; set; }
    public string CentroClassificacaoNome { get; set; }
    public string PessoaNome { get; set; }
    public decimal Valor { get; set; }
    public decimal ValorReal { get; set; }

    public string TipoDescricao => EhCredito ? "Crédito" : "Débito";

    public string CaminhoCategoria => string.IsNullOrEmpty(CategoriaPaiNome)
        ? CategoriaNome
        : $"{CategoriaPaiNome} / {CategoriaNome}";
}
