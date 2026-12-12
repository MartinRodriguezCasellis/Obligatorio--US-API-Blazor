using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class EstablecimientoResponsableConfiguration : IEntityTypeConfiguration<EstablecimientoResponsable>
    {
        public void Configure(EntityTypeBuilder<EstablecimientoResponsable> builder)
        {
            builder.ToTable("EstablecimientoResponsable");
            builder.HasKey(e => new { e.EstablecimientoId, e.UsuarioId });

            builder.Property(e => e.EstablecimientoId).ValueGeneratedNever().HasColumnType("int").IsRequired();
            builder.Property(e => e.UsuarioId).ValueGeneratedNever().HasColumnType("int").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => e.UsuarioId)
                .HasDatabaseName("ix_responsable_usuario");

            builder.HasOne(e => e.Establecimiento)
                .WithMany(e => e.Responsables)
                .HasForeignKey(e => e.EstablecimientoId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_responsable_establecimiento");

            builder.HasOne(e => e.Usuario)
                .WithMany(e => e.EstablecimientosResponsables)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_responsable_usuario");
        }
    }
}

