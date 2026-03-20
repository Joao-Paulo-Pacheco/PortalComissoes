using static Portal.Domain.Enumeradores;

namespace Portal.Web.ViewModels
{
    public class ListarInvoiceViewModel
    {
        public Guid Id { get; set; }
        public int Numero { get; set; }
        public DateTime DataEmissao { get; set; }
        public Guid VendedorId { get; set; }
        public string NomeVendedor { get; set; }
        public string Cliente { get; set; }
        public string DocumentoCliente { get; set; }
        public decimal ValorTotal { get; set; }
        public StatusInvoice Status { get; set; }
        public decimal ValorComissao { get; set; }
    }
}
