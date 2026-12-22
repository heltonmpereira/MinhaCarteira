using System;

namespace MinhaCarteira.Definicao.Relatorio.MovimentoBancarioPeriodo;

public class MovimentoBancarioPeriodoItem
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
}
