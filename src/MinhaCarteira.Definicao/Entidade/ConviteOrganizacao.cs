using System;
using MinhaCarteira.Definicao.Interface.Entidade;

namespace MinhaCarteira.Definicao.Entidade;

public class ConviteOrganizacao : IEntidade<Guid>, IOrganizacao
{
    public Guid Id { get; set; }

    public string Email { get; set; }

    public string Token { get; set; }

    public DateTime DataExpiracao { get; set; }

    public bool Aceito { get; set; }
    public DateTime? DataAceite { get; set; }

    public Guid? OrganizacaoId { get; set; }
    public Organizacao Organizacao { get; set; }

    public Guid? CriadoPorUsuarioId { get; set; }

    public DateTime DataCadastro { get; set; }
    public DateTime DataAtualizacao { get; set; }

    public bool Deletado { get; set; }
}
