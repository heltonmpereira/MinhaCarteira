using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Modelo.Data;
using MinhaCarteira.Modelo.Repositorio.Base;

namespace MinhaCarteira.Modelo.Repositorio;

public class ConviteOrganizacaoRepositorio(IDbContext contexto)
    : BaseRepositorio<ConviteOrganizacao, Guid>(contexto), IConviteOrganizacaoRepositorio
{
    protected override IQueryable<ConviteOrganizacao> AdicionarIncludes(
        IQueryable<ConviteOrganizacao> source, params object[] args)
    {
        return source.Include(i => i.Organizacao);
    }

    public async Task<ConviteOrganizacao> ObterPorToken(string token)
    {
        // Consulta pública (sem autenticação), portanto não aplica o filtro por organização.
        return await Tabela
            .Include(i => i.Organizacao)
            .FirstOrDefaultAsync(c => c.Token == token && !c.Deletado)
            .ConfigureAwait(false);
    }

    public async Task<bool> ExisteUsuario(string email, string username)
    {
        return await Contexto.Set<Usuario>()
            .AnyAsync(u => u.Email == email || u.Username == username)
            .ConfigureAwait(false);
    }

    public async Task<Usuario> AceitarConvite(ConviteOrganizacao convite, Usuario usuario)
    {
        usuario.OrganizacaoId = convite.OrganizacaoId.Value;
        await Contexto.Set<Usuario>().AddAsync(usuario).ConfigureAwait(false);
        await Contexto.SaveChangesAsync().ConfigureAwait(false);

        convite.Aceito = true;
        convite.DataAceite = DateTime.Now;
        Tabela.Attach(convite);
        Contexto.Entry(convite).Property(p => p.Aceito).IsModified = true;
        Contexto.Entry(convite).Property(p => p.DataAceite).IsModified = true;
        await Contexto.SaveChangesAsync().ConfigureAwait(false);

        Contexto.ChangeTracker.Clear();
        return usuario;
    }
}
