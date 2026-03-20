using Portal.Application.DTOs;
using Portal.Domain.Entities.Vendedores;

namespace Portal.Application.AppServices.Vendedores
{
    public interface IAplicVendedor
    {
        void Inserir(SalvarVendedorDTO dto);
        List<Vendedor> RecuperarTodos();
        void Ativar(Guid id);
        void Inativar(Guid id);
        void Editar(Guid id, SalvarVendedorDTO dto);
        void Remover(Guid id);
        Vendedor RecuperarPorId(Guid id);
    }
}
