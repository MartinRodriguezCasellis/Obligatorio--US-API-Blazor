using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuario");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.NombreCompleto).HasMaxLength(150).HasColumnType("varchar(150)").IsRequired();
            builder.Property(e => e.Email).HasMaxLength(254).HasColumnType("varchar(254)").IsRequired();
            builder.Property(e => e.PasswordHash).HasMaxLength(255).HasColumnType("varchar(255)").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => e.Email).IsUnique();
        }
    }
}

