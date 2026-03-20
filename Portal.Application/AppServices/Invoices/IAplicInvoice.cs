using Portal.Application.DTOs;
using Portal.Domain.Entities.Invoices;

namespace Portal.Application.AppServices.Invoices
{
    public interface IAplicInvoice
    {
        Guid Inserir(InserirInvoiceDTO dto);
        void Editar(Guid id, EditarInvoiceDTO dto);
        List<Invoice> RecuperarTodos();
        void Remover(Guid id);
        List<Invoice> RecuperarTodosComIncludes();
        Invoice RecuperarPorId(Guid id);
        void Aprovar(Guid id);
        void Cancelar(Guid id);
    }
}