using System.Security.Cryptography;
using static Portal.Domain.Enumeradores;

namespace Portal.Application.DTOs
{
    public class InserirInvoiceDTO
    {
            public Guid VendedorId { get; set; }
            public DateTime DataEmissao { get; set; }
            public string Cliente { get; set; }
            public string DocumentoCliente { get; set; }
            public decimal ValorTotal { get; set; }
            public string? Observacoes { get; set; }
    }

    public class EditarInvoiceDTO
    {
        public Guid? Id { get; set; }
        public Guid VendedorId { get; set; }
        public string Cliente { get; set; }
        public string DocumentoCliente { get; set; }
        public decimal ValorTotal { get; set; }
        public StatusInvoice Status { get; set; }
        public string? Observacoes { get; set; }
    }
}
