using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities.Comissoes;
using Portal.Domain.Entities.Invoices;
using Portal.Domain.Entities.Vendedores;

namespace Portal.Infra.Data.Repository.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Vendedor> Vendedores { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Comissao> Comissoes { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
