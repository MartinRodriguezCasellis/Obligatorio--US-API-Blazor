using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class TareaConfiguration : IEntityTypeConfiguration<Tarea>
    {
        public void Configure(EntityTypeBuilder<Tarea> builder)
        {
            builder.ToTable("Tarea", table =>
            {
                table.HasCheckConstraint("chk_tarea_estado", "Estado IN ('Pendiente', 'EnCurso', 'Realizada', 'Cancelada')");
                table.HasCheckConstraint("chk_tarea_cierre", "((Estado IN ('Pendiente', 'EnCurso')) AND CerradaPorId IS NULL AND FechaHoraCierre IS NULL) OR ((Estado IN ('Realizada', 'Cancelada')) AND CerradaPorId IS NOT NULL AND FechaHoraCierre IS NOT NULL AND CostoTotal IS NOT NULL)");
                table.HasCheckConstraint("chk_tarea_fechas", "FechaHoraCierre IS NULL OR FechaHoraCierre >= FechaHoraCreacion");
                table.HasCheckConstraint("chk_tarea_costo", "CostoTotal IS NULL OR CostoTotal >= 0");
                table.HasCheckConstraint("chk_tarea_superficie", "SuperficieObjetivoHa IS NULL OR SuperficieObjetivoHa > 0");
                table.HasCheckConstraint("chk_tarea_ubicacion", "(Latitud IS NULL AND Longitud IS NULL AND EventoOrigenId IS NOT NULL) OR (Latitud IS NOT NULL AND Longitud IS NOT NULL)");
                table.HasCheckConstraint("chk_tarea_latitud", "Latitud BETWEEN -90 AND 90");
                table.HasCheckConstraint("chk_tarea_longitud", "Longitud BETWEEN -180 AND 180");
                table.HasCheckConstraint("chk_tarea_version", "Version >= 1");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.CampaniaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.EventoOrigenId).HasColumnType("int");
            builder.Property(e => e.TipoTareaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.ContratistaId).HasColumnType("int");
            builder.Property(e => e.CreadaPorId).HasColumnType("int").IsRequired();
            builder.Property(e => e.FechaHoraCreacion).HasColumnType("datetime").IsRequired();
            builder.Property(e => e.Descripcion).HasColumnType("text").IsRequired();
            builder.Property(e => e.Latitud).HasPrecision(9, 6);
            builder.Property(e => e.Longitud).HasPrecision(9, 6);
            builder.Property(e => e.SuperficieObjetivoHa).HasPrecision(12, 4);
            builder.Property(e => e.Estado).HasMaxLength(15).HasColumnType("varchar(15)").IsRequired().HasDefaultValue("Pendiente");
            builder.Property(e => e.CerradaPorId).HasColumnType("int");
            builder.Property(e => e.FechaHoraCierre).HasColumnType("datetime");
            builder.Property(e => e.CostoTotal).HasPrecision(14, 2);
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);
            builder.Property(e => e.Version).HasColumnType("int").IsRequired().HasDefaultValue(1);

            builder.HasIndex(e => new { e.CampaniaId, e.Estado })
                .HasDatabaseName("ix_tarea_campania_estado");

            builder.HasIndex(e => e.EventoOrigenId)
                .HasDatabaseName("ix_tarea_evento");

            builder.HasIndex(e => e.ContratistaId)
                .HasDatabaseName("ix_tarea_contratista");

            builder.HasOne(e => e.Campania)
                .WithMany(e => e.Tareas)
                .HasForeignKey(e => e.CampaniaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tarea_campania");

            builder.HasOne(e => e.EventoOrigen)
                .WithMany(e => e.Tareas)
                .HasForeignKey(e => e.EventoOrigenId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tarea_evento");

            builder.HasOne(e => e.TipoTarea)
                .WithMany(e => e.Tareas)
                .HasForeignKey(e => e.TipoTareaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tarea_tipo");

            builder.HasOne(e => e.Contratista)
                .WithMany(e => e.Tareas)
                .HasForeignKey(e => e.ContratistaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tarea_contratista");

            builder.HasOne(e => e.CreadaPor)
                .WithMany(e => e.TareasCreadas)
                .HasForeignKey(e => e.CreadaPorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tarea_creador");

            builder.HasOne(e => e.CerradaPor)
                .WithMany(e => e.TareasCerradas)
                .HasForeignKey(e => e.CerradaPorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tarea_cierre");
        }
    }
}

