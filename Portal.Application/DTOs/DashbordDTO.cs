namespace Portal.Application.DTOs
{
    public class DashboardDTO
    {
        public int TotalInvoices { get; set; }
        public int TotalPendentes { get; set; }
        public int TotalAprovadas { get; set; }
        public int TotalCanceladas { get; set; }
        public decimal ValorTotalAprovadas { get; set; }
        public int InvoicesUltimos30Dias { get; set; }
        public decimal TotalComissoesPendentes { get; set; }
        public decimal TotalComissoesPagas { get; set; }
        public List<ComissaoPorVendedorDTO> ComissoesPorVendedor { get; set; } = new();
        public List<TopVendedorDTO> Top5Vendedores { get; set; } = new();
    }

    public class DashboardFiltroDTO
    {
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public Guid? VendedorId { get; set; }
        public int? StatusInvoice { get; set; }
    }

    public class ComissaoPorVendedorDTO
    {
        public string NomeVendedor { get; set; }
        public decimal TotalComissoes { get; set; }
    }

    public class TopVendedorDTO
    {
        public string NomeVendedor { get; set; }
        public decimal ValorComissao { get; set; }
    }
}
