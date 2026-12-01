using System;

namespace MinhaCarteira.Definicao;

public class ConciliarParcelaRequest
{
    public Guid Id => ParcelaId;      // usado pela validação de posse ([ValidarPosse])
    public Guid ParcelaId { get; set; }
    public string MovimentosBancariosId { get; set; }
}
