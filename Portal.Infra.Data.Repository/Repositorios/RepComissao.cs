using Portal.Domain.Entities.Comissoes;
using Portal.Infra.Data.Repository.Data;
namespace Portal.Infra.Data.Repository.Repositorios
{
    public class RepComissao : IRepComissao
    {
        #region ctor
        private readonly AppDbContext _context;
        public RepComissao(AppDbContext context)
        {
            _context = context;
        }
        #endregion

        #region Inserir

        public void Inserir(Comissao comissao)
        {
            _context.Comissoes.Add(comissao);
            _context.SaveChanges();
        }
        #endregion

        #region Editar
        public void Editar(Comissao comissao)
        {
            _context.Comissoes.Update(comissao);
            _context.SaveChanges();
        }
        #endregion
    }
}
