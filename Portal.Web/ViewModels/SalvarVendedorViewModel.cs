using System.ComponentModel.DataAnnotations;

namespace Portal.Web.ViewModels.Vendedores
{
    public class SalvarVendedorViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "O nome completo é obrigatório.")]
        [StringLength(200, ErrorMessage = "O nome completo deve ter no máximo 200 caracteres.")]
        public string NomeCompleto { get; set; }

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        public string Cpf { get; set; }

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email inválido.")]
        public string Email { get; set; }

        public string? Telefone { get; set; }

        [Required(ErrorMessage = "O percentual de comissão é obrigatório.")]
        [Range(0, 15, ErrorMessage = "O percentual de comissão deve estar entre 0% e 15%.")]
        public decimal PercentualComissao { get; set; }
    }
}