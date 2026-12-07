using System;
using MinhaCarteira.Definicao.Interface.Entidade;

namespace MinhaCarteira.Definicao.Entidade;

public class AporteSonho : IEntidade<Guid>, IProprietario, IOrganizacao
{
    public Guid Id { get; set; }
    public Guid SonhoId { get; set; }
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public string Observacao { get; set; }
    public bool Deletado { get; set; }

    public DateTime DataCriacao { get; set; }
    public DateTime? DataAlteracao { get; set; }
    
    public Guid? OrganizacaoId { get; set; }
    public Organizacao Organizacao { get; set; }

    public Guid? CriadoPorUsuarioId { get; set; }
    public Usuario CriadoPorUsuario { get; set; }

    public Guid ProprietarioId { get; set; }
}
