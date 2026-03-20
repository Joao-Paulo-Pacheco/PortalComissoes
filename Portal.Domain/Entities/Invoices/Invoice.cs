using Portal.Domain.Entities.Comissoes;
using Portal.Domain.Entities.Vendedores;
using Portal.Domain.Validation;
using static Portal.Domain.Enumeradores;

namespace Portal.Domain.Entities.Invoices
{
    public class Invoice
    {
        public Guid Id { get; private set; }
        public int Numero { get; private set; }
        public DateTime DataEmissao { get; private set; }
        public Guid VendedorId { get; private set; }
        public string Cliente { get; private set; }
        public string DocumentoCliente { get; private set; }
        public decimal ValorTotal { get; private set; }
        public StatusInvoice Status { get; private set; }
        public string? Observacoes { get; private set; }

        public Vendedor Vendedor { get; private set; }
        public Comissao Comissao { get; private set; }

        protected Invoice() { }

        public Invoice(
            Guid vendedorId,
            string cliente,
            string documentoCliente,
            decimal valorTotal,
            int numero,
            string? observacoes = null
            )
        {

            #region Validações

            if (vendedorId == Guid.Empty)
                throw new Exception("O vendedor é obrigatório.");

            if (string.IsNullOrWhiteSpace(cliente))
                throw new Exception("O cliente é obrigatório.");

            if (cliente.Length > 200)
                throw new Exception("O cliente deve ter no máximo 200 caracteres.");

            if (string.IsNullOrWhiteSpace(documentoCliente))
                throw new Exception("O CPF/CNPJ do cliente é obrigatório.");

            if (valorTotal <= 0)
                throw new Exception("O valor total da invoice deve ser maior que zero.");

            if (!string.IsNullOrWhiteSpace(observacoes) && observacoes.Length > 500)
                throw new Exception("As observações devem ter no máximo 500 caracteres.");
            #endregion

            Id = Guid.NewGuid();
            Numero = numero;
            DataEmissao = DateTime.UtcNow;
            VendedorId = vendedorId;
            Cliente = cliente.Trim();
            DocumentoCliente = SomenteNumeros(documentoCliente);
            ValorTotal = decimal.Round(valorTotal, 2, MidpointRounding.AwayFromZero);
            Observacoes = observacoes?.Trim();
            Status = StatusInvoice.Pendente;
        }

        #region Aprovar

        public void Aprovar()
        {
            if (Status == StatusInvoice.Cancelada)
                throw new Exception("Não é possível aprovar uma invoice cancelada.");

            Status = StatusInvoice.Aprovada;
        }
        #endregion

        #region Cancelar

        public void Cancelar()
        {
            if (Status == StatusInvoice.Aprovada)
                throw new Exception("Não é possível cancelar uma invoice aprovada.");

            Status = StatusInvoice.Cancelada;
        }
        #endregion

        #region AlterarVendedor

        public void AlterarVendedor(Guid vendedorId)
        {
            if (Status == StatusInvoice.Aprovada)
                throw new Exception("Não é permitido alterar o vendedor de uma invoice aprovada.");

            if (vendedorId == Guid.Empty)
                throw new Exception("O vendedor é obrigatório.");

            VendedorId = vendedorId;
        }
        #endregion

        #region Alterar

        public void Alterar(
            string cliente,
            string documentoCliente,
            decimal valorTotal,
            string? observacoes)
        {
            if (string.IsNullOrWhiteSpace(cliente))
                throw new Exception("O cliente é obrigatório.");

            if (cliente.Length > 200)
                throw new Exception("O cliente deve ter no máximo 200 caracteres.");

            if (string.IsNullOrWhiteSpace(documentoCliente))
                throw new Exception("O CPF/CNPJ do cliente é obrigatório.");

            if (valorTotal <= 0)
                throw new Exception("O valor total da invoice deve ser maior que zero.");

            if (!string.IsNullOrWhiteSpace(observacoes) && observacoes.Length > 500)
                throw new Exception("As observações devem ter no máximo 500 caracteres.");

            Cliente = cliente.Trim();
            DocumentoCliente = SomenteNumeros(documentoCliente);
            ValorTotal = decimal.Round(valorTotal, 2, MidpointRounding.AwayFromZero);
            Observacoes = observacoes?.Trim();
        }
        #endregion

        #region SomenteNumeros

        private static string SomenteNumeros(string valor)
        {
            var soNumeros = new string(valor.Where(char.IsDigit).ToArray());

            if (soNumeros.Length == 11)
            {
                // Valida CPF
                new Cpf(soNumeros);
            }
            else if (soNumeros.Length == 14)
            {
                // Validar cnpj
                new Cnpj(soNumeros);
            }
            else
            {
                throw new Exception("Número de documento inválido. Informe um CNPJ ou CPF válido.");
            }

            return soNumeros;
        }
        #endregion
    }
}
