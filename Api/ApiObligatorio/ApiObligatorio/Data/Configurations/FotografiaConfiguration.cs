using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class FotografiaConfiguration : IEntityTypeConfiguration<Fotografia>
    {
        public void Configure(EntityTypeBuilder<Fotografia> builder)
        {
            builder.ToTable("Fotografia", table =>
            {
                table.HasCheckConstraint("chk_fotografia_contexto_exclusivo", "(EventoId IS NOT NULL AND EjecucionTareaId IS NULL) OR (EventoId IS NULL AND EjecucionTareaId IS NOT NULL)");
                table.HasCheckConstraint("chk_fotografia_latitud", "Latitud BETWEEN -90 AND 90");
                table.HasCheckConstraint("chk_fotografia_longitud", "Longitud BETWEEN -180 AND 180");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.EventoId).HasColumnType("int");
            builder.Property(e => e.EjecucionTareaId).HasColumnType("int");
            builder.Property(e => e.TomadaPorId).HasColumnType("int").IsRequired();
            builder.Property(e => e.FechaHoraToma).HasColumnType("datetime").IsRequired();
            builder.Property(e => e.Latitud).HasPrecision(9, 6).IsRequired();
            builder.Property(e => e.Longitud).HasPrecision(9, 6).IsRequired();
            builder.Property(e => e.ClaveArchivo).HasMaxLength(255).HasColumnType("varchar(255)").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);
            builder.Property(e => e.ClaveCliente).HasColumnType("char(36)");

            builder.HasIndex(e => e.ClaveArchivo).IsUnique();

            builder.HasIndex(e => new { e.ClaveCliente, e.TomadaPorId })
                .IsUnique()
                .HasDatabaseName("uq_fotografia_clave_cliente");

            builder.HasIndex(e => e.EventoId)
                .HasDatabaseName("ix_fotografia_evento");

            builder.HasIndex(e => e.EjecucionTareaId)
                .HasDatabaseName("ix_fotografia_ejecucion");

            builder.HasOne(e => e.Evento)
                .WithMany(e => e.Fotografias)
                .HasForeignKey(e => e.EventoId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_fotografia_evento");

            builder.HasOne(e => e.EjecucionTarea)
                .WithMany(e => e.Fotografias)
                .HasForeignKey(e => e.EjecucionTareaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_fotografia_ejecucion");

            builder.HasOne(e => e.TomadaPor)
                .WithMany(e => e.FotografiasTomadas)
                .HasForeignKey(e => e.TomadaPorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_fotografia_autor");
        }
    }
}

