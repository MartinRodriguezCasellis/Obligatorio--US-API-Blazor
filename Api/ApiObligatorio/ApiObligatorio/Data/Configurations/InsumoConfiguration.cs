using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class InsumoConfiguration : IEntityTypeConfiguration<Insumo>
    {
        public void Configure(EntityTypeBuilder<Insumo> builder)
        {
            builder.ToTable("Insumo");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.EmpresaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.Nombre).HasMaxLength(150).HasColumnType("varchar(150)").IsRequired();
            builder.Property(e => e.UnidadMedida).HasMaxLength(20).HasColumnType("varchar(20)").IsRequired();
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.EmpresaId, e.Nombre, e.UnidadMedida }).IsUnique()
                .HasDatabaseName("uq_insumo_empresa_nombre_unidad");

            builder.HasOne(e => e.Empresa)
                .WithMany(e => e.Insumos)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_insumo_empresa");
        }
    }
}

