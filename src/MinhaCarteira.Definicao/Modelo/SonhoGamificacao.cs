using System;
using System.Collections.Generic;

namespace MinhaCarteira.Definicao.Modelo;

public class SonhoGamificacao
{
    public int StreakMeses { get; set; }
    public int TotalAportes { get; set; }
    public decimal TotalAportado { get; set; }
    public int MetasConcluidas { get; set; }
    public int MetasAtivas { get; set; }
    public IList<ConquistaSonho> Conquistas { get; set; } = new List<ConquistaSonho>();
    public IList<AvisoSonho> Avisos { get; set; } = new List<AvisoSonho>();
}

public class ConquistaSonho
{
    public string Codigo { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public string Icone { get; set; }
    public bool Desbloqueada { get; set; }
    public int Progresso { get; set; }
}

public class AvisoSonho
{
    public string Tipo { get; set; }
    public string Icone { get; set; }
    public string Titulo { get; set; }
    public string Mensagem { get; set; }
    public Guid? SonhoId { get; set; }
}
