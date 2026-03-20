namespace Portal.Application.DTOs
{
    public class SalvarVendedorDTO
    {
        public Guid? Id { get; set; }
        public string Cpf { get; set; }
        public string Email { get; set; }
        public string? Telefone { get; set; }
        public string NomeCompleto { get; set; }
        public decimal PercentualComissao { get; set; }
    }
}
