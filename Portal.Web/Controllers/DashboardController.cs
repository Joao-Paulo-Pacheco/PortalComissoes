using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portal.Application.AppServices.Dashboards;
using Portal.Application.AppServices.Vendedores;
using Portal.Application.DTOs;
using Portal.Web.ViewModels;

namespace Portal.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IAplicDashboard _aplicDashboard;
        private readonly IAplicVendedor _aplicVendedor;

        public DashboardController(
            IAplicDashboard aplicDashboard,
            IAplicVendedor aplicVendedor)
        {
            _aplicDashboard = aplicDashboard;
            _aplicVendedor = aplicVendedor;
        }

        #region Index

        #endregion
        [HttpGet]
        public async Task<IActionResult> Index(
            DateTime? dataInicio,
            DateTime? dataFim,
            Guid? vendedorId,
            int? statusInvoice)
        {
            var filtro = new DashboardFiltroDTO
            {
                DataInicio = dataInicio,
                DataFim = dataFim,
                VendedorId = vendedorId,
                StatusInvoice = statusInvoice
            };

            var dto = _aplicDashboard.Recuperar(filtro);
            var vendedores = _aplicVendedor.RecuperarTodos();

            var vm = new DashboardViewModel
            {
                Filtro = new DashboardFiltroViewModel
                {
                    DataInicio = dataInicio,
                    DataFim = dataFim,
                    VendedorId = vendedorId,
                    StatusInvoice = statusInvoice
                },
                TotalInvoices = dto.TotalInvoices,
                TotalPendentes = dto.TotalPendentes,
                TotalAprovadas = dto.TotalAprovadas,
                TotalCanceladas = dto.TotalCanceladas,
                ValorTotalAprovadas = dto.ValorTotalAprovadas,
                InvoicesUltimos30Dias = dto.InvoicesUltimos30Dias,
                TotalComissoesPendentes = dto.TotalComissoesPendentes,
                TotalComissoesPagas = dto.TotalComissoesPagas,
                ComissoesPorVendedor = dto.ComissoesPorVendedor
                    .Select(x => new ComissaoPorVendedorViewModel
                    {
                        NomeVendedor = x.NomeVendedor,
                        TotalComissoes = x.TotalComissoes
                    }).ToList(),
                Top5Vendedores = dto.Top5Vendedores
                    .Select(x => new TopVendedorViewModel
                    {
                        NomeVendedor = x.NomeVendedor,
                        ValorComissao = x.ValorComissao
                    }).ToList(),
                Vendedores = vendedores.Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = v.NomeCompleto
                }).ToList(),
                Statuses = new List<SelectListItem>
            {
                new("Pendente", "0"),
                new("Aprovada", "1"),
                new("Cancelada", "2")
            }
            };

            return View(vm);
        }
    }
}
