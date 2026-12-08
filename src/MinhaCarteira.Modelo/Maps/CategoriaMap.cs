using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Modelo.Maps.Base;

namespace MinhaCarteira.Modelo.Maps;

public class CategoriaMap : BaseMap<Categoria, Guid>
{
    public override void Configure(EntityTypeBuilder<Categoria> builder)
    {
        base.Configure(builder);
        builder.Property(p => p.DataCriacao).HasColumnType("timestamp without time zone");
        builder.Property(p => p.DataAlteracao).HasColumnType("timestamp without time zone");

        builder.Property(p => p.IdAuxiliar).HasMaxLength(250);
        builder.Property(p => p.Nome).HasMaxLength(250);
        builder.Property(p => p.Caminho).HasMaxLength(250);
        //builder.Property(p => p.NomeArquivo).HasMaxLength(250);

        builder
            .HasOne(o => o.Icone)
            .WithMany()
            .HasForeignKey(a => a.IconeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasOne(o => o.Organizacao)
            .WithMany()
            .HasForeignKey(f => f.OrganizacaoId)
            .OnDelete(DeleteBehavior.NoAction);

        builder
            .HasOne(o => o.CriadoPorUsuario)
            .WithMany()
            .HasForeignKey(f => f.CriadoPorUsuarioId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(i => i.OrganizacaoId);
    }
}
