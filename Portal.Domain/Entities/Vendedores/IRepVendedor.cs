namespace Portal.Domain.Entities.Vendedores
{
    public interface IRepVendedor
    {
        void Inserir(Vendedor vendedor);
        Vendedor RecuperarPorId(Guid id);
        bool TemVendedorComMesmoCpf(string cpf, Guid? id);
        bool TemVendedorComMesmoEmail(string email, Guid? id);
        List<Vendedor> RecuperarTodos();
        void Editar(Vendedor vendedor);
        void Remover(Vendedor vendedor);
    }
}
