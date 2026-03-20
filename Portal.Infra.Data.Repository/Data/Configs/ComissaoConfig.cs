using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities.Comissoes;

namespace Portal.Infra.Data.Repository.Data.Configs
{
    public class ComissaoConfig : IEntityTypeConfiguration<Comissao>
    {
        public void Configure(EntityTypeBuilder<Comissao> entity)
        {
            entity.ToTable("P_COMISSOES");

            entity.HasKey(c => c.Id);

            entity.Property(c => c.ValorBase)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(c => c.PercentualAplicado)
                .HasColumnType("decimal(5,2)")
                .IsRequired();

            entity.Property(c => c.ValorComissao)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(c => c.Status)
                .IsRequired();

            entity.Property(c => c.DataCalculo)
                .IsRequired();

            entity.Property(c => c.DataPagamento);
        }
    }
}
