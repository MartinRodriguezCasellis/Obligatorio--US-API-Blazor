using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class CosechaConfiguration : IEntityTypeConfiguration<Cosecha>
    {
        public void Configure(EntityTypeBuilder<Cosecha> builder)
        {
            builder.ToTable("Cosecha", table =>
            {
                table.HasCheckConstraint("chk_cosecha_produccion", "ProduccionKg >= 0");
                table.HasCheckConstraint("chk_cosecha_superficie", "SuperficieCosechadaHa > 0");
                table.HasCheckConstraint("chk_cosecha_destino", "Destino IN ('Grano', 'Silo', 'Fardo', 'Otro')");
            });
            builder.HasKey(e => e.TareaId);

            builder.Property(e => e.TareaId).ValueGeneratedNever().HasColumnType("int").IsRequired();
            builder.Property(e => e.CampaniaCultivoId).HasColumnType("int").IsRequired();
            builder.Property(e => e.ProduccionKg).HasPrecision(14, 3).IsRequired();
            builder.Property(e => e.SuperficieCosechadaHa).HasPrecision(12, 4).IsRequired();
            builder.Property(e => e.Destino).HasMaxLength(15).HasColumnType("varchar(15)").IsRequired();

            builder.HasIndex(e => e.CampaniaCultivoId)
                .HasDatabaseName("ix_cosecha_campaniacultivo");

            builder.HasOne(e => e.Tarea)
                .WithOne(e => e.Cosecha)
                .HasForeignKey<Cosecha>(e => e.TareaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_cosecha_tarea");

            builder.HasOne(e => e.CampaniaCultivo)
                .WithMany(e => e.Cosechas)
                .HasForeignKey(e => e.CampaniaCultivoId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_cosecha_campaniacultivo");
        }
    }
}

