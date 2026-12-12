using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class EventoConfiguration : IEntityTypeConfiguration<Evento>
    {
        public void Configure(EntityTypeBuilder<Evento> builder)
        {
            builder.ToTable("Evento", table =>
            {
                table.HasCheckConstraint("chk_evento_latitud", "Latitud BETWEEN -90 AND 90");
                table.HasCheckConstraint("chk_evento_longitud", "Longitud BETWEEN -180 AND 180");
                table.HasCheckConstraint("chk_evento_version", "Version >= 1");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.CampaniaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.TipoEventoId).HasColumnType("int").IsRequired();
            builder.Property(e => e.RegistradoPorId).HasColumnType("int").IsRequired();
            builder.Property(e => e.FechaHoraOcurrencia).HasColumnType("datetime").IsRequired();
            builder.Property(e => e.Latitud).HasPrecision(9, 6).IsRequired();
            builder.Property(e => e.Longitud).HasPrecision(9, 6).IsRequired();
            builder.Property(e => e.Descripcion).HasColumnType("text").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);
            builder.Property(e => e.Version).HasColumnType("int").IsRequired().HasDefaultValue(1);
            builder.Property(e => e.ClaveCliente).HasColumnType("char(36)");

            builder.HasIndex(e => new { e.ClaveCliente, e.RegistradoPorId })
                .IsUnique()
                .HasDatabaseName("uq_evento_clave_cliente");

            builder.HasIndex(e => new { e.CampaniaId, e.FechaHoraOcurrencia })
                .HasDatabaseName("ix_evento_campania_fecha");

            builder.HasIndex(e => new { e.TipoEventoId, e.FechaHoraOcurrencia })
                .HasDatabaseName("ix_evento_tipo_fecha");

            builder.HasOne(e => e.Campania)
                .WithMany(e => e.Eventos)
                .HasForeignKey(e => e.CampaniaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_evento_campania");

            builder.HasOne(e => e.TipoEvento)
                .WithMany(e => e.Eventos)
                .HasForeignKey(e => e.TipoEventoId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_evento_tipo");

            builder.HasOne(e => e.RegistradoPor)
                .WithMany(e => e.EventosRegistrados)
                .HasForeignKey(e => e.RegistradoPorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_evento_registrador");
        }
    }
}

