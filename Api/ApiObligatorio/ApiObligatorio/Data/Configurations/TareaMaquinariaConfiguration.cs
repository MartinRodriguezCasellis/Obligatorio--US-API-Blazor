using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class TareaMaquinariaConfiguration : IEntityTypeConfiguration<TareaMaquinaria>
    {
        public void Configure(EntityTypeBuilder<TareaMaquinaria> builder)
        {
            builder.ToTable("TareaMaquinaria");
            builder.HasKey(e => new { e.TareaId, e.MaquinariaId });

            builder.Property(e => e.TareaId).ValueGeneratedNever().HasColumnType("int").IsRequired();
            builder.Property(e => e.MaquinariaId).ValueGeneratedNever().HasColumnType("int").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => e.MaquinariaId)
                .HasDatabaseName("ix_tareamaquinaria_maquinaria");

            builder.HasOne(e => e.Tarea)
                .WithMany(e => e.Maquinarias)
                .HasForeignKey(e => e.TareaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tareamaquinaria_tarea");

            builder.HasOne(e => e.Maquinaria)
                .WithMany(e => e.TareasMaquinarias)
                .HasForeignKey(e => e.MaquinariaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tareamaquinaria_maquinaria");
        }
    }
}

