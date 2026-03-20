using Portal.Application.DTOs;
using Portal.Domain.Entities.Vendedores;

namespace Portal.Application.AppServices.Vendedores
{
    public class AplicVendedor : IAplicVendedor
    {
        #region ctor
        private readonly IRepVendedor _repVendedor;
        public AplicVendedor(IRepVendedor repVendedor)
        {
            _repVendedor = repVendedor;
        }
        #endregion

        #region Inserir
        public void Inserir(SalvarVendedorDTO dto)
        {
            if (_repVendedor.TemVendedorComMesmoCpf(dto.Cpf, null))
            {
                throw new Exception("CPF já cadastrado.");
            }

            if (_repVendedor.TemVendedorComMesmoEmail(dto.Email, null))
            {
                throw new Exception("Email já cadastrado.");
            }

            var novoVendedor = new Vendedor(dto.NomeCompleto, dto.Cpf, dto.Email, dto.Telefone, dto.PercentualComissao);

            _repVendedor.Inserir(novoVendedor);
        }
        #endregion

        #region RecuperarTodos
        public List<Vendedor> RecuperarTodos()
        {
            return _repVendedor.RecuperarTodos();
        }
        #endregion

        #region Ativar
        public void Ativar(Guid id)
        {
            var vendedor = _repVendedor.RecuperarPorId(id);
            vendedor.Ativar();

            _repVendedor.Editar(vendedor);
        }
        #endregion

        #region Inativar
        public void Inativar(Guid id)
        {
            var vendedor = _repVendedor.RecuperarPorId(id);
            vendedor.Inativar();

            _repVendedor.Editar(vendedor);
        }
        #endregion

        #region Editar
        public void Editar(Guid id, SalvarVendedorDTO dto)
        {
            if (_repVendedor.TemVendedorComMesmoEmail(dto.Email, id))
            {
                throw new Exception("Email já cadastrado.");
            }

            var vendedor = _repVendedor.RecuperarPorId(id);
            vendedor.Editar(dto.NomeCompleto, dto.Email, dto.Telefone, dto.PercentualComissao);

            _repVendedor.Editar(vendedor);
        }
        #endregion

        #region Remover
        public void Remover(Guid id)
        {
            Vendedor vendedor = _repVendedor.RecuperarPorId(id);

            _repVendedor.Remover(vendedor);
        }
        #endregion

        #region RecuperarPorId
        public Vendedor RecuperarPorId(Guid id)
        {
            return _repVendedor.RecuperarPorId(id);
        }
        #endregion
    }
}
