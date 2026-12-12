using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class TareaInsumoConfiguration : IEntityTypeConfiguration<TareaInsumo>
    {
        public void Configure(EntityTypeBuilder<TareaInsumo> builder)
        {
            builder.ToTable("TareaInsumo", table =>
            {
                table.HasCheckConstraint("chk_tareainsumo_cantidad", "Cantidad > 0");
            });
            builder.HasKey(e => new { e.TareaId, e.InsumoId });

            builder.Property(e => e.TareaId).ValueGeneratedNever().HasColumnType("int").IsRequired();
            builder.Property(e => e.InsumoId).ValueGeneratedNever().HasColumnType("int").IsRequired();
            builder.Property(e => e.Cantidad).HasPrecision(14, 3).IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => e.InsumoId)
                .HasDatabaseName("ix_tareainsumo_insumo");

            builder.HasOne(e => e.Tarea)
                .WithMany(e => e.Insumos)
                .HasForeignKey(e => e.TareaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tareainsumo_tarea");

            builder.HasOne(e => e.Insumo)
                .WithMany(e => e.TareasInsumos)
                .HasForeignKey(e => e.InsumoId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tareainsumo_insumo");
        }
    }
}

