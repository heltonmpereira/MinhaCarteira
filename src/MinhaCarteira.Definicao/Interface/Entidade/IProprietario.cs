using System;

namespace MinhaCarteira.Definicao.Interface.Entidade;

public interface IProprietario
{
    Guid ProprietarioId { get; set; }
}

public interface IProprietarioOpcional
{
    Guid? ProprietarioId { get; set; }
}
