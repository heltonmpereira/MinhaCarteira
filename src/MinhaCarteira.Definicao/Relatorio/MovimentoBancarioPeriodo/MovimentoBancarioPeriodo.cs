using System;
using System.Collections.Generic;

namespace MinhaCarteira.Definicao.Relatorio.MovimentoBancarioPeriodo;

public class MovimentoBancarioPeriodo
{
    public DateTime DataInicial { get; set; }
    public DateTime DataFinal { get; set; }
    public decimal SaldoInicial { get; set; }
    public decimal TotalEntradas { get; set; }
    public decimal TotalSaidas { get; set; }
    public decimal SaldoLiquido { get; set; }
    public decimal SaldoFinal { get; set; }
    public List<MovimentoBancarioPeriodoItem> Itens { get; set; } = new();
}
