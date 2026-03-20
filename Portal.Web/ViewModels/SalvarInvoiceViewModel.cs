using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using static Portal.Domain.Enumeradores;

namespace Portal.Web.ViewModels
{

    public class SalvarInvoiceViewModel
    {
        public Guid? Id { get; set; }

        [Display(Name = "Vendedor")]
        [Required(ErrorMessage = "O vendedor é obrigatório.")]
        public Guid VendedorId { get; set; }

        [Display(Name = "Cliente")]
        [Required(ErrorMessage = "O cliente é obrigatório.")]
        [StringLength(200, ErrorMessage = "O cliente deve ter no máximo 200 caracteres.")]
        public string Cliente { get; set; }

        [Display(Name = "CPF/CNPJ do Cliente")]
        [Required(ErrorMessage = "O CPF/CNPJ do cliente é obrigatório.")]
        public string DocumentoCliente { get; set; }

        [Display(Name = "Valor Total")]
        [Required(ErrorMessage = "O valor total é obrigatório.")]
        public decimal ValorTotal { get; set; }

        [Display(Name = "Status")]
        public StatusInvoice Status { get; set; }

        [Display(Name = "Observações")]
        [StringLength(500, ErrorMessage = "As observações devem ter no máximo 500 caracteres.")]
        public string? Observacoes { get; set; }

        public List<SelectListItem> Vendedores { get; set; } = new();
        public List<SelectListItem> Statuses { get; set; } = new();
    }
}
