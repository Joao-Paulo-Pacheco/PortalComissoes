using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities.Comissoes;
using Portal.Domain.Entities.Invoices;

namespace Portal.Infra.Data.Repository.Data.Configs
{

    public class InvoiceConfig : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> entity)
        {
            entity.ToTable("P_INVOICES");

            // PK
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Numero)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasIndex(i => i.Numero)
                .IsUnique();

            entity.Property(i => i.DataEmissao)
                .IsRequired();

            entity.Property(i => i.Cliente)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(i => i.DocumentoCliente)
                .IsRequired()
                .HasMaxLength(14);

            entity.Property(i => i.ValorTotal)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(i => i.Observacoes)
                .HasMaxLength(500);

            entity.Property(i => i.Status)
                .IsRequired();

            entity.HasOne(i => i.Vendedor)
                .WithMany(v => v.Invoices)
                .HasForeignKey(i => i.VendedorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.Comissao)
                .WithOne()
                .HasForeignKey<Comissao>(c => c.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
