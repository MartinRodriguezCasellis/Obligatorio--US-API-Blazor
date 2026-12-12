using ApiObligatorio.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiObligatorio.Data.Configurations
{
    public class ContratistaConfiguration : IEntityTypeConfiguration<Contratista>
    {
        public void Configure(EntityTypeBuilder<Contratista> builder)
        {
            builder.ToTable("Contratista");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int").IsRequired();
            builder.Property(e => e.EmpresaId).HasColumnType("int").IsRequired();
            builder.Property(e => e.NombreORazonSocial).HasMaxLength(150).HasColumnType("varchar(150)").IsRequired();
            builder.Property(e => e.DocumentoORut).HasMaxLength(30).HasColumnType("varchar(30)");
            builder.Property(e => e.Telefono).HasMaxLength(30).HasColumnType("varchar(30)");
            builder.Property(e => e.Activo).HasColumnType("tinyint(1)").IsRequired().HasDefaultValue(true).HasSentinel(true);

            builder.HasIndex(e => new { e.EmpresaId, e.DocumentoORut }).IsUnique()
                .HasDatabaseName("uq_contratista_empresa_documento");

            builder.HasOne(e => e.Empresa)
                .WithMany(e => e.Contratistas)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_contratista_empresa");
        }
    }
}

