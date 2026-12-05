using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Modelo.Maps.Base;

namespace MinhaCarteira.Modelo.Maps;

public class AporteSonhoMap : BaseMap<AporteSonho, Guid>
{
    public override void Configure(EntityTypeBuilder<AporteSonho> builder)
    {
        base.Configure(builder);
        builder.Property(p => p.Data).HasColumnType("timestamp without time zone");
        builder.Property(p => p.DataCriacao).HasColumnType("timestamp without time zone");
        builder.Property(p => p.DataAlteracao).HasColumnType("timestamp without time zone");

        builder.Property(p => p.Observacao).HasMaxLength(500);
        builder.Property(p => p.Valor).HasPrecision(18, 2);

        builder
            .HasOne<Sonho>()
            .WithMany()
            .HasForeignKey(f => f.SonhoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
