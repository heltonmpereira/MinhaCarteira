using System;

namespace MinhaCarteira.Definicao;

public class ConciliarParcelaRequest
{
    public Guid ParcelaId { get; set; }
    public string MovimentosBancariosId { get; set; }
}
