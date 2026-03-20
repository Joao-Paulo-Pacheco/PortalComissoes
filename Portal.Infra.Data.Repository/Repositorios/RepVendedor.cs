using Portal.Domain.Entities.Vendedores;
using Portal.Infra.Data.Repository.Data;
using static Portal.Domain.Enumeradores;

namespace Portal.Infra.Data.Repository.Repositorios
{
    public class RepVendedor : IRepVendedor
    {
        #region ctor
        private readonly AppDbContext _context;

        public RepVendedor(AppDbContext context)
        {
            _context = context;
        }
        #endregion

        #region Inserir

        public void Inserir(Vendedor vendedor)
        {
            _context.Vendedores.Add(vendedor);
            _context.SaveChanges();
        }
        #endregion

        #region RecuperarPorId

        public Vendedor RecuperarPorId(Guid id)
        {
            Vendedor? vendedor = _context.Vendedores.Find(id);

            return vendedor ?? throw new Exception("Vendedor não encontrado.");
        }
        #endregion

        #region TemVendedorComMesmoCpf

        public bool TemVendedorComMesmoCpf(string cpf, Guid? id)
        {
            return _context.Vendedores.Any(v => v.Cpf.Value == cpf && id != v.Id);
        }
        #endregion

        #region TemVendedorComMesmoEmail

        public bool TemVendedorComMesmoEmail(string email, Guid? id)
        {
            return _context.Vendedores.Any(v => v.Email.Value == email && v.Id != id);
        }
        #endregion

        #region RecuperarTodos

        public List<Vendedor> RecuperarTodos()
        {
            return _context.Vendedores.ToList();
        }
        #endregion

        #region Editar
        public void Editar(Vendedor vendedor)
        {
            if (_context.Invoices.Any(e => e.VendedorId == vendedor.Id && e.Status == StatusInvoice.Aprovada))
            {
                throw new Exception("Não é permitido alterar dados do vendedor que tem Invoice aprovada.");
            }

            _context.Vendedores.Update(vendedor);
            _context.SaveChanges();
        }
        #endregion

        #region Remover
        public void Remover(Vendedor vendedor)
        {
            if (_context.Invoices.Any(i => i.VendedorId == vendedor.Id))
            {
                throw new Exception("Não é permitido exluir vendedor que possui comissões registradas.");
            }

            _context.Vendedores.Remove(vendedor);
            _context.SaveChanges();
        }
        #endregion
    }
}
