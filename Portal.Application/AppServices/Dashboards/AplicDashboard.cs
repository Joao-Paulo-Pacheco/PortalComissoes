using Portal.Application.DTOs;
using Portal.Domain.Entities.Invoices;
using static Portal.Domain.Enumeradores;

namespace Portal.Application.AppServices.Dashboards
{
    public class AplicDashboard : IAplicDashboard
    {
        #region ctor

        private readonly IRepInvoice _repInvoice;
        public AplicDashboard(IRepInvoice repInvoice)
        {
            _repInvoice = repInvoice;
        }
        #endregion

        #region Recuperar

        public DashboardDTO Recuperar(DashboardFiltroDTO filtro)
        {
            var query = _repInvoice.RecuperarTodosComIncludes().AsQueryable();

            if (filtro.DataInicio.HasValue)
                query = query.Where(i => i.DataEmissao.Date >= filtro.DataInicio.Value.Date);

            if (filtro.DataFim.HasValue)
                query = query.Where(i => i.DataEmissao.Date <= filtro.DataFim.Value.Date);

            if (filtro.VendedorId.HasValue)
                query = query.Where(i => i.VendedorId == filtro.VendedorId.Value);

            if (filtro.StatusInvoice.HasValue)
                query = query.Where(i => (int)i.Status == filtro.StatusInvoice.Value);

            var invoices = query.ToList();

            #region View

            var dto = new DashboardDTO
            {
                TotalInvoices = invoices.Count,
                TotalPendentes = invoices.Count(i => i.Status == StatusInvoice.Pendente),
                TotalAprovadas = invoices.Count(i => i.Status == StatusInvoice.Aprovada),
                TotalCanceladas = invoices.Count(i => i.Status == StatusInvoice.Cancelada),
                ValorTotalAprovadas = invoices
                    .Where(i => i.Status == StatusInvoice.Aprovada)
                    .Sum(i => i.ValorTotal),
                InvoicesUltimos30Dias = invoices
                    .Count(i => i.DataEmissao >= DateTime.UtcNow.AddDays(-30)),
                TotalComissoesPendentes = invoices
                    .Where(i => i.Comissao != null && i.Comissao.Status == StatusComissao.Pendente)
                    .Sum(i => i.Comissao.ValorComissao),
                TotalComissoesPagas = invoices
                    .Where(i => i.Comissao != null && i.Comissao.Status == StatusComissao.Paga)
                    .Sum(i => i.Comissao.ValorComissao),
                ComissoesPorVendedor = invoices
                    .Where(i => i.Comissao != null)
                    .GroupBy(i => i.Vendedor.NomeCompleto)
                    .Select(g => new ComissaoPorVendedorDTO
                    {
                        NomeVendedor = g.Key,
                        TotalComissoes = g.Sum(x => x.Comissao.ValorComissao)
                    })
                    .OrderByDescending(x => x.TotalComissoes)
                    .ToList(),
                Top5Vendedores = invoices
                    .Where(i => i.Comissao != null)
                    .GroupBy(i => i.Vendedor.NomeCompleto)
                    .Select(g => new TopVendedorDTO
                    {
                        NomeVendedor = g.Key,
                        ValorComissao = g.Sum(x => x.Comissao.ValorComissao)
                    })
                    .OrderByDescending(x => x.ValorComissao)
                    .Take(5)
                    .ToList()
            };
            #endregion

            return dto;
        }
        #endregion
    }
}
