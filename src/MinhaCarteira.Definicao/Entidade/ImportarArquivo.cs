using System;
using MinhaCarteira.Definicao.Interface.Entidade;

namespace MinhaCarteira.Definicao.Entidade;

public class ImportarArquivo : IEntidade<Guid>, IProprietario, IOrganizacao
{
    public Guid Id { get; set; }
    public DateTime DataCriacao { get; set; }
    public Guid ContaBancariaId { get; set; }
    public ContaBancaria ContaBancaria { get; set; }
    public bool Deletado { get; set; }

    public Guid ProprietarioId { get; set; }
    public Usuario Proprietario { get; set; }

    public Guid? OrganizacaoId { get; set; }
    public Organizacao Organizacao { get; set; }

    public Guid? CriadoPorUsuarioId { get; set; }
    public Usuario CriadoPorUsuario { get; set; }
}