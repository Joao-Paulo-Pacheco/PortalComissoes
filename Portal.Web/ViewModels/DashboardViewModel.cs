using Microsoft.AspNetCore.Mvc.Rendering;

namespace Portal.Web.ViewModels
{
    public class DashboardViewModel
    {
        public DashboardFiltroViewModel Filtro { get; set; } = new();

        public int TotalInvoices { get; set; }
        public int TotalPendentes { get; set; }
        public int TotalAprovadas { get; set; }
        public int TotalCanceladas { get; set; }
        public decimal ValorTotalAprovadas { get; set; }
        public int InvoicesUltimos30Dias { get; set; }
        public decimal TotalComissoesPendentes { get; set; }
        public decimal TotalComissoesPagas { get; set; }

        public List<ComissaoPorVendedorViewModel> ComissoesPorVendedor { get; set; } = new();
        public List<TopVendedorViewModel> Top5Vendedores { get; set; } = new();

        public List<SelectListItem> Vendedores { get; set; } = new();
        public List<SelectListItem> Statuses { get; set; } = new();
    }

    public class DashboardFiltroViewModel
    {
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public Guid? VendedorId { get; set; }
        public int? StatusInvoice { get; set; }
    }

    public class ComissaoPorVendedorViewModel
    {
        public string NomeVendedor { get; set; }
        public decimal TotalComissoes { get; set; }
    }

    public class TopVendedorViewModel
    {
        public string NomeVendedor { get; set; }
        public decimal ValorComissao { get; set; }
    }
}
