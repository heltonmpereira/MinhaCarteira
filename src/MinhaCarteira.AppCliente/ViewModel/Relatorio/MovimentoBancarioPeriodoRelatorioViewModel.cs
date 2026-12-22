using System;
using System.Collections.Generic;
using MinhaCarteira.AppCliente.ViewModel.Relatorio.MovimentoBancarioPeriodo;

namespace MinhaCarteira.AppCliente.ViewModel.Relatorio;

public class MovimentoBancarioPeriodoRelatorioViewModel
{
    public DateTime DataInicial { get; set; }
    public DateTime DataFinal { get; set; }
    public List<Guid> ContasBancariasIds { get; set; } = new();
    public IEnumerable<ContaBancariaViewModel> ContasBancarias { get; set; }
    public MovimentoBancarioPeriodoViewModel MovimentoBancarioPeriodo { get; set; }
}
