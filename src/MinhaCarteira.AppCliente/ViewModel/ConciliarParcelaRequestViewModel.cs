using System;

namespace MinhaCarteira.AppCliente.ViewModel;

public class ConciliarParcelaRequestViewModel
{
    public Guid ParcelaId { get; set; }
    public string MovimentosBancariosId { get; set; }
}
