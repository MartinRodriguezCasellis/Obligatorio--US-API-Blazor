using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class AuditoriaConfiguration : IEntityTypeConfiguration<Auditoria>
    {
        public void Configure(EntityTypeBuilder<Auditoria> builder)
        {
            builder.ToTable("Auditoria", table =>
            {
                table.HasCheckConstraint("chk_auditoria_accion", "Accion IN ('Alta', 'Modificacion', 'Inactivacion', 'Reactivacion')");
            });
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("bigint").IsRequired();
            builder.Property(e => e.UsuarioId).HasColumnType("int").IsRequired();
            builder.Property(e => e.EmpresaId).HasColumnType("int");
            builder.Property(e => e.FechaHoraCambio).HasColumnType("datetime").IsRequired();
            builder.Property(e => e.Entidad).HasMaxLength(80).HasColumnType("varchar(80)").IsRequired();
            builder.Property(e => e.ClaveRegistro).HasColumnType("json").IsRequired();
            builder.Property(e => e.Accion).HasMaxLength(20).HasColumnType("varchar(20)").IsRequired();
            builder.Property(e => e.Cambios).HasColumnType("json").IsRequired();

            builder.HasIndex(e => new { e.EmpresaId, e.FechaHoraCambio })
                .HasDatabaseName("ix_auditoria_empresa_fecha");

            builder.HasIndex(e => new { e.UsuarioId, e.FechaHoraCambio })
                .HasDatabaseName("ix_auditoria_usuario_fecha");

            builder.HasOne(e => e.Usuario)
                .WithMany(e => e.Auditorias)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_auditoria_usuario");

            builder.HasOne(e => e.Empresa)
                .WithMany(e => e.Auditorias)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_auditoria_empresa");
        }
    }
}

