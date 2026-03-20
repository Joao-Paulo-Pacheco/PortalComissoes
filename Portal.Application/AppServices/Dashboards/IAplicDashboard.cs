using Portal.Application.DTOs;

namespace Portal.Application.AppServices.Dashboards
{
    public interface IAplicDashboard
    {
        DashboardDTO Recuperar(DashboardFiltroDTO filtro);
    }
}