using System;
using System.ComponentModel.DataAnnotations.Schema;
using MinhaCarteira.Definicao.Interface.Entidade;

namespace MinhaCarteira.Definicao.Entidade;

public class Arquivo : IEntidade<Guid>, IProprietarioOpcional, IOrganizacaoOpcional
{
    public Guid Id { get; set; }
    public bool Deletado { get; set; }
    public Guid? ProprietarioId { get; set; }
    public DateTime DataCadastro { get; set; }

    public string SubPasta { get; set; }
    public string Nome { get; set; }
    public string Extensao { get; set; }

    public Guid? OrganizacaoId { get; set; }
    public Organizacao Organizacao { get; set; }

    public Guid? CriadoPorUsuarioId { get; set; }
    public Usuario CriadoPorUsuario { get; set; }

    [NotMapped]
    public string Conteudo { get; set; }
}