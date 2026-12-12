using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class EjecucionTareaConfiguration : IEntityTypeConfiguration<EjecucionTarea>
    {
        public void Configure(EntityTypeBuilder<EjecucionTarea> builder)
        {
            builder.ToTable("EjecucionTarea", table =>
            {
                table.HasCheckConstraint("chk_ejecucion_superficie", "SuperficieTrabajadaHa IS NULL OR SuperficieTrabajadaHa > 0");
                table.HasCheckConstraint("chk_ejecucion_version", "Version >= 1");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.TareaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.FechaHoraRealizacion).HasColumnType("datetime").IsRequired();
            builder.Property(e => e.RealizadaPorId).HasColumnType("int");
            builder.Property(e => e.RegistradaPorId).HasColumnType("int").IsRequired();
            builder.Property(e => e.SuperficieTrabajadaHa).HasPrecision(12, 4);
            builder.Property(e => e.Observaciones).HasColumnType("text");
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);
            builder.Property(e => e.Version).HasColumnType("int").IsRequired().HasDefaultValue(1);
            builder.Property(e => e.ClaveCliente).HasColumnType("char(36)");

            builder.HasIndex(e => new { e.ClaveCliente, e.RegistradaPorId })
                .IsUnique()
                .HasDatabaseName("uq_ejecucion_clave_cliente");

            builder.HasIndex(e => new { e.TareaId, e.FechaHoraRealizacion })
                .HasDatabaseName("ix_ejecucion_tarea_fecha");

            builder.HasOne(e => e.Tarea)
                .WithMany(e => e.Ejecuciones)
                .HasForeignKey(e => e.TareaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ejecucion_tarea");

            builder.HasOne(e => e.RealizadaPor)
                .WithMany(e => e.EjecucionesRealizadas)
                .HasForeignKey(e => e.RealizadaPorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ejecucion_ejecutor");

            builder.HasOne(e => e.RegistradaPor)
                .WithMany(e => e.EjecucionesRegistradas)
                .HasForeignKey(e => e.RegistradaPorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ejecucion_registrador");
        }
    }
}

