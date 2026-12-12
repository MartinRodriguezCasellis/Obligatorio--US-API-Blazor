using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class TipoTareaConfiguration : IEntityTypeConfiguration<TipoTarea>
    {
        public void Configure(EntityTypeBuilder<TipoTarea> builder)
        {
            builder.ToTable("TipoTarea");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.Codigo).HasMaxLength(40).HasColumnType("varchar(40)").IsRequired();
            builder.Property(e => e.Nombre).HasMaxLength(100).HasColumnType("varchar(100)").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => e.Codigo).IsUnique();

            builder.HasIndex(e => e.Nombre).IsUnique();
        }
    }
}

