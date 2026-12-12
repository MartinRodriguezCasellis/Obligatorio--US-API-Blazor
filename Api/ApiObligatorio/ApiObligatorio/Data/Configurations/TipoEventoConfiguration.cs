using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class TipoEventoConfiguration : IEntityTypeConfiguration<TipoEvento>
    {
        public void Configure(EntityTypeBuilder<TipoEvento> builder)
        {
            builder.ToTable("TipoEvento", table =>
            {
                table.HasCheckConstraint("chk_tipoevento_categoria", "Categoria IN ('Maleza', 'Plaga', 'Enfermedad', 'Climatico', 'Otro')");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.Nombre).HasMaxLength(120).HasColumnType("varchar(120)").IsRequired();
            builder.Property(e => e.Categoria).HasMaxLength(20).HasColumnType("varchar(20)").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.Categoria, e.Nombre }).IsUnique()
                .HasDatabaseName("uq_tipoevento_categoria_nombre");
        }
    }
}

