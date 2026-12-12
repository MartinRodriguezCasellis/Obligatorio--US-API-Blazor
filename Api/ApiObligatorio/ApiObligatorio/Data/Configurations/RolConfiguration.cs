using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class RolConfiguration : IEntityTypeConfiguration<Rol>
    {
        public void Configure(EntityTypeBuilder<Rol> builder)
        {
            builder.ToTable("Rol", table =>
            {
                table.HasCheckConstraint("chk_rol_ambito", "Ambito IN ('Plataforma', 'Empresa')");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.Nombre).HasMaxLength(60).HasColumnType("varchar(60)").IsRequired();
            builder.Property(e => e.Ambito).HasMaxLength(15).HasColumnType("varchar(15)").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => e.Nombre).IsUnique();
        }
    }
}

