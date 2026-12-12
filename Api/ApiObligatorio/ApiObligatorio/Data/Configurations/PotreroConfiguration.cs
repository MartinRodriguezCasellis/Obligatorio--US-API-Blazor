using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class PotreroConfiguration : IEntityTypeConfiguration<Potrero>
    {
        public void Configure(EntityTypeBuilder<Potrero> builder)
        {
            builder.ToTable("Potrero", table =>
            {
                table.HasCheckConstraint("chk_potrero_superficie", "SuperficieHa > 0");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.EstablecimientoId).HasColumnType("int").IsRequired();
            builder.Property(e => e.Nombre).HasMaxLength(100).HasColumnType("varchar(100)").IsRequired();
            builder.Property(e => e.LimitesGeoJson).HasColumnType("json").IsRequired();
            builder.Property(e => e.SuperficieHa).HasPrecision(12, 4).IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.EstablecimientoId, e.Nombre })
                .HasDatabaseName("ix_potrero_establecimiento_nombre");

            builder.HasOne(e => e.Establecimiento)
                .WithMany(e => e.Potreros)
                .HasForeignKey(e => e.EstablecimientoId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_potrero_establecimiento");
        }
    }
}

