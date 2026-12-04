using System;

namespace MinhaCarteira.Definicao.Modelo;

public class ItemBuscaGlobal<TPK>
{
    public TPK Id { get; set; }
    public string Modulo { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public string Controlador { get; set; }
    public string Area { get; set; }
}
