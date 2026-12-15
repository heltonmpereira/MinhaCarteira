using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Interface.Repositorio;
using MinhaCarteira.Definicao.Modelo.Usuario;
using MinhaCarteira.Modelo.Data;
using MinhaCarteira.Modelo.Repositorio.Base;

namespace MinhaCarteira.Modelo.Repositorio;

public class UsuarioRepositorio(IDbContext contexto) : BaseRepositorio<Usuario, Guid>(contexto), IUsuarioRepositorio
{
    protected override IQueryable<Usuario> AdicionarIncludes(IQueryable<Usuario> source, params object[] args)
    {
        return source
            .Include(i => i.Organizacao)
            .Include(i => i.Papeis)
                .ThenInclude(ti => ti.Papel);
    }

    public async Task<bool> AlterarSenha(Usuario model)
    {
        Tabela.Attach(model);
        Contexto.Entry(model).Property(p => p.PasswordHash).IsModified = true;
        Contexto.Entry(model).Property(p => p.CodigoRedefinicaoSenha).IsModified = true;
        await Contexto.SaveChangesAsync();

        return true;
    }

    public async Task<bool> AlterarSenhaComCodigoRedefinicao(Usuario model)
    {
        Tabela.Attach(model);
        Contexto.Entry(model).Property(p => p.PasswordHash).IsModified = true;
        Contexto.Entry(model).Property(p => p.CodigoRedefinicaoSenha).IsModified = true;
        await Contexto.SaveChangesAsync();

        return true;
    }

    public async Task<Organizacao> Registrar(Organizacao organizacao)
    {
        await using var transacao = await Contexto.Database
            .BeginTransactionAsync()
            .ConfigureAwait(false);

        var user = organizacao.Administrador;
        organizacao.Administrador = null;
        await Contexto.Organizacoes.AddAsync(organizacao).ConfigureAwait(false);

        await Contexto.SaveChangesAsync().ConfigureAwait(false);

        user.Organizacao = organizacao;
        await Contexto.Usuarios.AddAsync(user).ConfigureAwait(false);
        await Contexto.SaveChangesAsync().ConfigureAwait(false);

        // O usuário registrado é o administrador da organização.
        organizacao.AdministradorId = user.Id;
        organizacao.Administrador = user;

        // Concede o papel de Admin ao administrador da organização recém-criada.
        var papelAdmin = await Contexto.Papeis
            .FirstOrDefaultAsync(p => p.Nome == "Admin")
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Papel Admin não encontrado para concluir o cadastro da organização.");

        await Contexto.Set<UsuarioPapel>().AddAsync(new UsuarioPapel
        {
            Id = Guid.NewGuid(),
            UsuarioId = user.Id,
            PapelId = papelAdmin.Id,
            OrganizacaoId = organizacao.Id
        }).ConfigureAwait(false);

        await Contexto.SaveChangesAsync().ConfigureAwait(false);
        await transacao.CommitAsync().ConfigureAwait(false);

        Contexto.ChangeTracker.Clear();
        return organizacao;
    }

    public async Task<UsuarioRedefinirSenha> RedefinirSenha(Usuario model)
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        model.CodigoRedefinicaoSenha = Convert.ToHexString(bytes);

        Tabela.Attach(model);
        Contexto.Entry(model).Property(p => p.CodigoRedefinicaoSenha).IsModified = true;
        await Contexto.SaveChangesAsync();

        var retorno = new UsuarioRedefinirSenha()
        {
            Id = model.Id,
            CodigoRedefinicaoSenha = model.CodigoRedefinicaoSenha,
        };

        return retorno;
    }
}