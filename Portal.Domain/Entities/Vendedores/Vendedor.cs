using Portal.Domain.Entities.Invoices;
using Portal.Domain.Validation;

namespace Portal.Domain.Entities.Vendedores
{
    public class Vendedor
    {
        #region ctor

        public Vendedor(string nome, string cpf, string email, string telefone, decimal percentual)
        {
            Id = Guid.NewGuid();
            NomeCompleto = nome;
            Cpf = new Cpf(cpf);
            Email = new Email(email);
            PercentualComissao = percentual;
            Telefone = telefone;
            Ativo = true;
            DataCadastro = DateTime.UtcNow;
        }

        protected Vendedor() { }
        #endregion

        public Guid Id { get; private set; }
        public Cpf Cpf { get; private set; }
        public Email Email { get; private set; }
        public string Telefone { get; private set; }
        public bool Ativo { get; private set; }
        public DateTime DataCadastro { get; private set; }

        private string _nomeCompleto;
        public string NomeCompleto
        {
            get => _nomeCompleto;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("O nome completo é obrigatório.");

                if (value.Length > 200)
                    throw new Exception("O nome completo deve ter no máximo 200 caracteres.");

                _nomeCompleto = value;
            }
        }

        private decimal _percentualComissao;
        public decimal PercentualComissao
        {
            get => _percentualComissao;
            private set
            {
                if (value < 0 || value > 15)
                    throw new Exception("O percentual de comissão deve estar entre 0% e 15%.");

                _percentualComissao = value;
            }
        }

        public List<Invoice> Invoices { get; private set; }

        #region Funções

        public void Inativar() => Ativo = false;
        public void Ativar() => Ativo = true;

        public void Editar(string nome, string email, string telefone, decimal percentual)
        {
            NomeCompleto = nome;
            Email = new Email(email);
            PercentualComissao = percentual;
            Telefone = telefone;
        }
        #endregion
    }
}
