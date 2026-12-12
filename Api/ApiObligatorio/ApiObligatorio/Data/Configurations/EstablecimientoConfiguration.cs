using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class EstablecimientoConfiguration : IEntityTypeConfiguration<Establecimiento>
    {
        public void Configure(EntityTypeBuilder<Establecimiento> builder)
        {
            builder.ToTable("Establecimiento", table =>
            {
                table.HasCheckConstraint("chk_establecimiento_superficie", "SuperficieHa > 0");
                table.HasCheckConstraint("chk_establecimiento_punto", "(Latitud IS NULL AND Longitud IS NULL) OR (Latitud IS NOT NULL AND Longitud IS NOT NULL)");
                table.HasCheckConstraint("chk_establecimiento_latitud", "Latitud BETWEEN -90 AND 90");
                table.HasCheckConstraint("chk_establecimiento_longitud", "Longitud BETWEEN -180 AND 180");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.EmpresaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.Nombre).HasMaxLength(150).HasColumnType("varchar(150)").IsRequired();
            builder.Property(e => e.Ubicacion).HasMaxLength(255).HasColumnType("varchar(255)").IsRequired();
            builder.Property(e => e.Latitud).HasPrecision(9, 6);
            builder.Property(e => e.Longitud).HasPrecision(9, 6);
            builder.Property(e => e.SuperficieHa).HasPrecision(12, 4).IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.EmpresaId, e.Nombre })
                .HasDatabaseName("ix_establecimiento_empresa_nombre");

            builder.HasOne(e => e.Empresa)
                .WithMany(e => e.Establecimientos)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_establecimiento_empresa");
        }
    }
}

