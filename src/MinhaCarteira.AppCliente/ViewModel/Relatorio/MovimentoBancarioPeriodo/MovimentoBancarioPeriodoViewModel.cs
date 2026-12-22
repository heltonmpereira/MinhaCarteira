using System;
using System.Collections.Generic;

namespace MinhaCarteira.AppCliente.ViewModel.Relatorio.MovimentoBancarioPeriodo;

public class MovimentoBancarioPeriodoViewModel
{
    public DateTime DataInicial { get; set; }
    public DateTime DataFinal { get; set; }
    public decimal SaldoInicial { get; set; }
    public decimal TotalEntradas { get; set; }
    public decimal TotalSaidas { get; set; }
    public decimal SaldoLiquido { get; set; }
    public decimal SaldoFinal { get; set; }
    public List<MovimentoBancarioPeriodoItemViewModel> Itens { get; set; } = new();
}
