using Portal.Application.DTOs;
using Portal.Domain.Entities.Comissoes;
using Portal.Domain.Entities.Invoices;
using Portal.Domain.Entities.Vendedores;
using Portal.Domain.Validation;
using static Portal.Domain.Enumeradores;

namespace Portal.Application.AppServices.Invoices
{
    public class AplicInvoice : IAplicInvoice
    {
        #region ctor

        private readonly IRepInvoice _repInvoice;
        private readonly IRepVendedor _repVendedor;
        private readonly IRepComissao _repComissao;

        public AplicInvoice(
            IRepInvoice repInvoice,
            IRepVendedor repVendedor,
            IRepComissao repComissao)
        {
            _repInvoice = repInvoice;
            _repVendedor = repVendedor;
            _repComissao = repComissao;
        }
        #endregion

        #region Inserir
        public Guid Inserir(InserirInvoiceDTO dto)
        {
            var vendedor = _repVendedor.RecuperarPorId(dto.VendedorId);

            if (vendedor is null)
                throw new Exception("Vendedor não encontrado.");

            if (!vendedor.Ativo)
                throw new Exception("O vendedor deve estar ativo para receber comissões.");

            ValidarDocumentoCliente(dto.DocumentoCliente);

            int proxNumeroSequencial = _repInvoice.GerarProximoNumeroSequencial();

            var invoice = new Invoice(
                dto.VendedorId,
                dto.Cliente,
                dto.DocumentoCliente,
                dto.ValorTotal,
                proxNumeroSequencial,
                dto.Observacoes);

            var comissao = new Comissao(
                invoice.Id,
                invoice.ValorTotal,
                vendedor.PercentualComissao);

            _repInvoice.Inserir(invoice);
            _repComissao.Inserir(comissao);

            return invoice.Id;
        }
        #endregion

        #region Editar

        public void Editar(Guid id, EditarInvoiceDTO dto)
        {
            var invoice = _repInvoice.RecuperarPorId(id);

            var vendedor = _repVendedor.RecuperarPorId(dto.VendedorId);

            if (!vendedor.Ativo)
                throw new Exception("O vendedor deve estar ativo para receber comissões.");

            ValidarDocumentoCliente(dto.DocumentoCliente);

            if (invoice.VendedorId != dto.VendedorId)
                invoice.AlterarVendedor(dto.VendedorId);

            invoice.Alterar(
                dto.Cliente,
                dto.DocumentoCliente,
                dto.ValorTotal,
                dto.Observacoes);

            if (dto.Status == StatusInvoice.Aprovada)
                invoice.Aprovar();
            else if (dto.Status == StatusInvoice.Cancelada)
                invoice.Cancelar();

            invoice.Comissao.Recalcular(invoice.ValorTotal, vendedor.PercentualComissao);

            _repInvoice.Editar(invoice);
        }
        #endregion

        #region ValidarDocumentoCliente

        private static void ValidarDocumentoCliente(string documento)
        {
            var numeros = new string(documento.Where(char.IsDigit).ToArray());

            if (numeros.Length == 11)
            {
                new Cpf(numeros);
            }
            else if (numeros.Length == 14)
            {
                // Validar cnpj
            }
        }
        #endregion

        #region RecuperarTodos
        public List<Invoice> RecuperarTodos()
        {
            return _repInvoice.RecuperarTodos();
        }
        #endregion

        #region Editar

        public void Remover(Guid id)
        {
            var invoice = _repInvoice.RecuperarPorId(id);
            _repInvoice.Remover(invoice);
        }
        #endregion

        #region RecuperarTodos
        public List<Invoice> RecuperarTodosComIncludes()
        {
            return _repInvoice.RecuperarTodosComIncludes();
        }
        #endregion

        #region RecuperarPorId

        public Invoice RecuperarPorId(Guid id)
        {
            return _repInvoice.RecuperarPorId(id);
        }
        #endregion
        
        #region Aprovar
        public void Aprovar(Guid id)
        {
            var invoice = RecuperarPorId(id);

            var vm = new EditarInvoiceDTO
            {
                Id = invoice.Id,
                VendedorId = invoice.VendedorId,
                Cliente = invoice.Cliente,
                DocumentoCliente = invoice.DocumentoCliente,
                ValorTotal = invoice.ValorTotal,
                Status = StatusInvoice.Aprovada,
                Observacoes = invoice.Observacoes
            };

            Editar(id, vm);
        }
        #endregion

        #region Cancelar
        public void Cancelar(Guid id)
        {
            var invoice = RecuperarPorId(id);

            var vm = new EditarInvoiceDTO
            {
                Id = invoice.Id,
                VendedorId = invoice.VendedorId,
                Cliente = invoice.Cliente,
                DocumentoCliente = invoice.DocumentoCliente,
                ValorTotal = invoice.ValorTotal,
                Status = StatusInvoice.Cancelada,
                Observacoes = invoice.Observacoes
            };

            Editar(id, vm);
        }
        #endregion
    }
}
