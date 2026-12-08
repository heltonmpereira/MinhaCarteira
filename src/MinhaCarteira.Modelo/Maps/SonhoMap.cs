using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Modelo.Maps.Base;

namespace MinhaCarteira.Modelo.Maps;

public class SonhoMap : BaseMap<Sonho, Guid>
{
    public override void Configure(EntityTypeBuilder<Sonho> builder)
    {
        base.Configure(builder);
        builder.Property(p => p.DataCriacao).HasColumnType("timestamp without time zone");
        builder.Property(p => p.DataAlteracao).HasColumnType("timestamp without time zone");
        builder.Property(p => p.Prazo).HasColumnType("timestamp without time zone");

        builder.Property(p => p.Nome).HasMaxLength(200);
        builder.Property(p => p.Descricao).HasMaxLength(500);
        builder.Property(p => p.ValorAlvo).HasPrecision(18, 2);
        builder.Property(p => p.ValorAportado).HasPrecision(18, 2);

        builder
            .HasOne(o => o.Organizacao)
            .WithMany()
            .HasForeignKey(f => f.OrganizacaoId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);

        builder
            .HasOne(o => o.CriadoPorUsuario)
            .WithMany()
            .HasForeignKey(f => f.CriadoPorUsuarioId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(i => i.OrganizacaoId);
    }
}
