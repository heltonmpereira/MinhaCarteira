using System;
using MinhaCarteira.Definicao.Interface.Entidade;

namespace MinhaCarteira.Definicao.Entidade;

public class Sonho : IEntidade<Guid>, IProprietario, IOrganizacao
{
    public Guid Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public decimal ValorAlvo { get; set; }
    public decimal ValorAportado { get; set; }
    public DateTime? Prazo { get; set; }
    public bool Deletado { get; set; }

    public DateTime DataCriacao { get; set; }
    public DateTime? DataAlteracao { get; set; }

    public Guid ProprietarioId { get; set; }

    public Guid? OrganizacaoId { get; set; }
    public Organizacao Organizacao { get; set; }

    public Guid? CriadoPorUsuarioId { get; set; }
    public Usuario CriadoPorUsuario { get; set; }
}
