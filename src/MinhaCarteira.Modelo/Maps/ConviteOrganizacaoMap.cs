using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Modelo.Maps.Base;

namespace MinhaCarteira.Modelo.Maps;

public class ConviteOrganizacaoMap : BaseMap<ConviteOrganizacao, Guid>
{
    public override void Configure(EntityTypeBuilder<ConviteOrganizacao> builder)
    {
        base.Configure(builder);

        builder.Property(p => p.DataCadastro).HasColumnType("timestamp without time zone");
        builder.Property(p => p.DataAtualizacao).HasColumnType("timestamp without time zone");
        builder.Property(p => p.DataExpiracao).HasColumnType("timestamp without time zone");
        builder.Property(p => p.DataAceite).HasColumnType("timestamp without time zone");

        builder.Property(p => p.Email).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Token).HasMaxLength(100).IsRequired();

        builder.HasIndex(i => i.Token).IsUnique();
        builder.HasIndex(i => i.OrganizacaoId);

        builder
            .HasOne(o => o.Organizacao)
            .WithMany()
            .HasForeignKey(o => o.OrganizacaoId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);
    }
}
