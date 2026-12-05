using System;
using System.Collections.Generic;

namespace MinhaCarteira.AppCliente.ViewModel;

public class SonhoGamificacaoViewModel
{
    public int StreakMeses { get; set; }
    public int TotalAportes { get; set; }
    public decimal TotalAportado { get; set; }
    public int MetasConcluidas { get; set; }
    public int MetasAtivas { get; set; }
    public IList<ConquistaSonhoViewModel> Conquistas { get; set; } = new List<ConquistaSonhoViewModel>();
    public IList<AvisoSonhoViewModel> Avisos { get; set; } = new List<AvisoSonhoViewModel>();
}

public class ConquistaSonhoViewModel
{
    public string Codigo { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public string Icone { get; set; }
    public bool Desbloqueada { get; set; }
    public int Progresso { get; set; }
}

public class AvisoSonhoViewModel
{
    public string Tipo { get; set; }
    public string Icone { get; set; }
    public string Titulo { get; set; }
    public string Mensagem { get; set; }
    public Guid? SonhoId { get; set; }
}
