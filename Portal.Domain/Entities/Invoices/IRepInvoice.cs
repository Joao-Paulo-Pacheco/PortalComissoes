namespace Portal.Domain.Entities.Invoices
{
    public interface IRepInvoice
    {
        void Inserir(Invoice Invoice);
        Invoice RecuperarPorId(Guid id);
        List<Invoice> RecuperarTodos();
        void Editar(Invoice Invoice);
        void Remover(Invoice Invoice);
        int GerarProximoNumeroSequencial();
        List<Invoice> RecuperarTodosComIncludes();
    }
}
