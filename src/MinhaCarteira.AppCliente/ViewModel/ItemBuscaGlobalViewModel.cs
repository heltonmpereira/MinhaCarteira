using System;

namespace MinhaCarteira.AppCliente.ViewModel;

public class ItemBuscaGlobalViewModel
{
    public Guid Id { get; set; }
    public string Modulo { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public string Controlador { get; set; }
    public string Area { get; set; }
}
