using static Portal.Domain.Enumeradores;

namespace Portal.Domain.Entities.Comissoes
{
    public class Comissao
    {
        public Guid Id { get; private set; }
        public Guid InvoiceId { get; private set; }
        public decimal ValorBase { get; private set; }
        public decimal PercentualAplicado { get; private set; }
        public decimal ValorComissao { get; private set; }
        public StatusComissao Status { get; private set; }
        public DateTime DataCalculo { get; private set; }
        public DateTime? DataPagamento { get; private set; }

        protected Comissao() { }

        public Comissao(Guid invoiceId, decimal valorBase, decimal percentualAplicado)
        {
            if (invoiceId == Guid.Empty)
                throw new Exception("A invoice é obrigatória.");

            if (valorBase <= 0)
                throw new Exception("O valor base da comissão deve ser maior que zero.");

            if (percentualAplicado < 0 || percentualAplicado > 15)
                throw new Exception("O percentual aplicado deve estar entre 0% e 15%.");

            Id = Guid.NewGuid();
            InvoiceId = invoiceId;
            ValorBase = decimal.Round(valorBase, 2, MidpointRounding.AwayFromZero);
            PercentualAplicado = percentualAplicado;
            ValorComissao = decimal.Round(
                ValorBase * (PercentualAplicado / 100m),
                2,
                MidpointRounding.AwayFromZero);
            Status = StatusComissao.Pendente;
            DataCalculo = DateTime.UtcNow;
        }


        #region Recalcular

        public void Recalcular(decimal novoValorBase, decimal novoPercentualAplicado)
        {
            if (Status == StatusComissao.Paga)
                throw new Exception("Não é possível recalcular uma comissão já paga.");

            if (novoValorBase <= 0)
                throw new Exception("O valor base da comissão deve ser maior que zero.");

            if (novoPercentualAplicado < 0 || novoPercentualAplicado > 15)
                throw new Exception("O percentual aplicado deve estar entre 0% e 15%.");

            ValorBase = decimal.Round(novoValorBase, 2, MidpointRounding.AwayFromZero);
            PercentualAplicado = novoPercentualAplicado;
            ValorComissao = decimal.Round(
                ValorBase * (PercentualAplicado / 100m),
                2,
                MidpointRounding.AwayFromZero);
            DataCalculo = DateTime.UtcNow;
        }
        #endregion
    }
}
