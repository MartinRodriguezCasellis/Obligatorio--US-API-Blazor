using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
    {
        public void Configure(EntityTypeBuilder<UsuarioRol> builder)
        {
            builder.ToTable("UsuarioRol");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.UsuarioId).HasColumnType("int").IsRequired();
            builder.Property(e => e.RolId).HasColumnType("int").IsRequired();
            builder.Property(e => e.EmpresaId).HasColumnType("int");
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.EmpresaId, e.UsuarioId })
                .HasDatabaseName("ix_usuariorol_empresa_usuario");

            builder.HasOne(e => e.Usuario)
                .WithMany(e => e.Roles)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_usuariorol_usuario");

            builder.HasOne(e => e.Rol)
                .WithMany(e => e.UsuariosRoles)
                .HasForeignKey(e => e.RolId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_usuariorol_rol");

            builder.HasOne(e => e.Empresa)
                .WithMany(e => e.UsuariosRoles)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_usuariorol_empresa");
        }
    }
}

