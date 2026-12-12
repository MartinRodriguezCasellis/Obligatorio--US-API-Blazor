using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ApiObligatorio.Data.Configurations
{
    public class CampaniaCultivoConfiguration : IEntityTypeConfiguration<CampaniaCultivo>
    {
        public void Configure(EntityTypeBuilder<CampaniaCultivo> builder)
        {
            var conversionFecha = new ValueConverter<DateOnly, DateTime>(
                fecha => fecha.ToDateTime(TimeOnly.MinValue),
                fecha => DateOnly.FromDateTime(fecha));
            builder.ToTable("CampaniaCultivo", table =>
            {
                table.HasCheckConstraint("chk_campaniacultivo_estado", "Estado IN ('EnCurso', 'Cosechado', 'Perdido')");
                table.HasCheckConstraint("chk_campaniacultivo_fin", "(Estado = 'EnCurso' AND FechaFin IS NULL) OR (Estado IN ('Cosechado', 'Perdido') AND FechaFin IS NOT NULL)");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.CampaniaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.CultivoId).HasColumnType("int").IsRequired();
            builder.Property(e => e.Estado).HasMaxLength(15).HasColumnType("varchar(15)").IsRequired().HasDefaultValue("EnCurso");
            builder.Property(e => e.FechaFin).HasColumnType("date").HasConversion(conversionFecha);
            builder.Property(e => e.Observaciones).HasColumnType("text");
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.CampaniaId, e.CultivoId }).IsUnique()
                .HasDatabaseName("uq_campaniacultivo");

            builder.HasOne(e => e.Campania)
                .WithMany(e => e.Cultivos)
                .HasForeignKey(e => e.CampaniaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_campaniacultivo_campania");

            builder.HasOne(e => e.Cultivo)
                .WithMany(e => e.CampaniasCultivos)
                .HasForeignKey(e => e.CultivoId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_campaniacultivo_cultivo");
        }
    }
}

