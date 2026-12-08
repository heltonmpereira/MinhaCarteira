using System;
using Microsoft.AspNetCore.Http;
using MinhaCarteira.Definicao.Interface.Entidade;

namespace MinhaCarteira.AppServer.Helper;

public sealed class ProprietarioAtual(IHttpContextAccessor accessor) : IProprietarioAtual
{
    public Guid? ProprietarioId =>
        Guid.TryParse(accessor.HttpContext?.User?.FindFirst("OrganizacaoId")?.Value, out var id)
            ? id
            : null;
}
