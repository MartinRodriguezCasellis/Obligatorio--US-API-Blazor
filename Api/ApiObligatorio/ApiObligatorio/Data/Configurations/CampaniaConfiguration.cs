using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ApiObligatorio.Data.Configurations
{
    public class CampaniaConfiguration : IEntityTypeConfiguration<Campania>
    {
        public void Configure(EntityTypeBuilder<Campania> builder)
        {
            var conversionFecha = new ValueConverter<DateOnly, DateTime>(
                fecha => fecha.ToDateTime(TimeOnly.MinValue),
                fecha => DateOnly.FromDateTime(fecha));
            builder.ToTable("Campania", table =>
            {
                table.HasCheckConstraint("chk_campania_fechas", "FechaFin IS NULL OR FechaFin >= FechaInicio");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.PotreroId).HasColumnType("int").IsRequired();
            builder.Property(e => e.FechaInicio).HasColumnType("date").HasConversion(conversionFecha).IsRequired();
            builder.Property(e => e.FechaFin).HasColumnType("date").HasConversion(conversionFecha);
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.PotreroId, e.FechaInicio })
                .HasDatabaseName("ix_campania_potrero_inicio");

            builder.HasOne(e => e.Potrero)
                .WithMany(e => e.Campanias)
                .HasForeignKey(e => e.PotreroId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_campania_potrero");
        }
    }
}

