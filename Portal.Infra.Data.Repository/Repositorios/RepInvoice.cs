using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities.Invoices;
using Portal.Infra.Data.Repository.Data;

namespace Portal.Infra.Data.Repository.Repositorios
{
    public class RepInvoice : IRepInvoice
    {
        #region ctor
        private readonly AppDbContext _context;

        public RepInvoice(AppDbContext context)
        {
            _context = context;
        }
        #endregion

        #region Inserir

        public void Inserir(Invoice Invoice)
        {
            _context.Invoices.Add(Invoice);
            _context.SaveChanges();
        }
        #endregion

        #region RecuperarPorId

        public Invoice RecuperarPorId(Guid id)
        {
            Invoice? Invoice = _context.Invoices.Include("Comissao").FirstOrDefault(r => r.Id == id);

            return Invoice ?? throw new Exception("Invoice não encontrado.");
        }
        #endregion

        #region RecuperarTodos

        public List<Invoice> RecuperarTodos()
        {
            return _context.Invoices.Include("Comissao").ToList();
        }
        #endregion

        #region Editar
        public void Editar(Invoice Invoice)
        {
            _context.Invoices.Update(Invoice);
            _context.SaveChanges();
        }
        #endregion

        #region Remover
        public void Remover(Invoice Invoice)
        {
            _context.Invoices.Remove(Invoice);
            _context.SaveChanges();
        }
        #endregion

        #region GerarProximoNumeroSequencial
        public int GerarProximoNumeroSequencial()
        {
            var maiorCodigo = RecuperarTodos().Select(x => x.Numero).ToList().DefaultIfEmpty(0).Max();

            maiorCodigo++;

            return maiorCodigo;
        }
        #endregion

        #region RecuperarTodosComIncludes

        public List<Invoice> RecuperarTodosComIncludes()
        {
            return _context.Invoices.Include("Comissao").Include("Vendedor").ToList();
        }
        #endregion
    }
}
