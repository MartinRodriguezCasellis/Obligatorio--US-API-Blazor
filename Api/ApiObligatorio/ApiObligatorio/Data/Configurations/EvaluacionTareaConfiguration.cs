using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class EvaluacionTareaConfiguration : IEntityTypeConfiguration<EvaluacionTarea>
    {
        public void Configure(EntityTypeBuilder<EvaluacionTarea> builder)
        {
            builder.ToTable("EvaluacionTarea", table =>
            {
                table.HasCheckConstraint("chk_evaluacion_resultado", "Resultado IN ('Resuelto', 'Parcial', 'NoResuelto', 'NoConcluyente')");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.TareaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.EvaluadaPorId).HasColumnType("int").IsRequired();
            builder.Property(e => e.FechaHoraEvaluacion).HasColumnType("datetime").IsRequired();
            builder.Property(e => e.Resultado).HasMaxLength(20).HasColumnType("varchar(20)").IsRequired();
            builder.Property(e => e.Observaciones).HasColumnType("text");
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.TareaId, e.FechaHoraEvaluacion })
                .HasDatabaseName("ix_evaluacion_tarea_fecha");

            builder.HasOne(e => e.Tarea)
                .WithMany(e => e.Evaluaciones)
                .HasForeignKey(e => e.TareaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_evaluacion_tarea");

            builder.HasOne(e => e.EvaluadaPor)
                .WithMany(e => e.EvaluacionesRealizadas)
                .HasForeignKey(e => e.EvaluadaPorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_evaluacion_usuario");
        }
    }
}

