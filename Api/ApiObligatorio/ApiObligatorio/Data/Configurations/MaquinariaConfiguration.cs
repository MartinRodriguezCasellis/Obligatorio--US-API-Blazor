using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class MaquinariaConfiguration : IEntityTypeConfiguration<Maquinaria>
    {
        public void Configure(EntityTypeBuilder<Maquinaria> builder)
        {
            builder.ToTable("Maquinaria");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.EmpresaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.Nombre).HasMaxLength(150).HasColumnType("varchar(150)").IsRequired();
            builder.Property(e => e.Identificacion).HasMaxLength(80).HasColumnType("varchar(80)");
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.EmpresaId, e.Identificacion }).IsUnique()
                .HasDatabaseName("uq_maquinaria_empresa_identificacion");

            builder.HasOne(e => e.Empresa)
                .WithMany(e => e.Maquinarias)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_maquinaria_empresa");
        }
    }
}

