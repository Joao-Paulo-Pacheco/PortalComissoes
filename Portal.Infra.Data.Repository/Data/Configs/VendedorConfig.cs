using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portal.Domain.Entities.Vendedores;

namespace Portal.Infra.Data.Repository.Data.Configs
{
    public class VendedorConfig : IEntityTypeConfiguration<Vendedor>
    {
        public void Configure(EntityTypeBuilder<Vendedor> entity)
        {
            entity.ToTable("P_VENDEDORES");

            entity.HasKey(v => v.Id);

            entity.Property(v => v.NomeCompleto)
                .IsRequired()
                .HasMaxLength(200);

            entity.OwnsOne(v => v.Cpf, cpf =>
            {
                cpf.Property(c => c.Value)
                    .HasColumnName("Cpf")
                    .IsRequired()
                    .HasMaxLength(11);
            });

            entity.OwnsOne(v => v.Cpf).HasIndex(c => c.Value).IsUnique();

            entity.OwnsOne(v => v.Email, email =>
            {
                email.Property(e => e.Value)
                    .HasColumnName("Email")
                    .IsRequired();
            });

            entity.OwnsOne(v => v.Email).HasIndex(e => e.Value).IsUnique();

            entity.Property(v => v.PercentualComissao)
                .IsRequired();

            entity.Property(v => v.Ativo)
                .IsRequired();

            entity.Property(v => v.DataCadastro)
                .IsRequired();
        }
    }
}
