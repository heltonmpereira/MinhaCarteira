using System;

namespace MinhaCarteira.Definicao.Interface.Entidade;

public interface IOrganizacao
{
    Guid OrganizacaoId { get; set; }
    Guid? CriadoPorUsuarioId { get; set; }
}

public interface IOrganizacaoOpcional
{
    Guid? OrganizacaoId { get; set; }
    Guid? CriadoPorUsuarioId { get; set; }
}
