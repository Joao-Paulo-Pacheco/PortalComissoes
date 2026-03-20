using Portal.Domain.Entities.Invoices;

namespace Portal.Tests.Domain
{
    public class InvoiceTests
    {
        #region Deve_Criar_Invoice_Valida

        [Fact]
        public void Deve_Criar_Invoice_Valida()
        {
            var invoice = new Invoice(
                Guid.NewGuid(),
                "Cliente Teste",
                "52998224725",
                1000m,
                1,
                "Observação"
            );

            Assert.Equal("Cliente Teste", invoice.Cliente);
            Assert.Equal(1000m, invoice.ValorTotal);
        }
        #endregion

        #region Deve_Rejeitar_Valor_Total_Invalido

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-100)]
        public void Deve_Rejeitar_Valor_Total_Invalido(decimal valorTotal)
        {
            Assert.Throws<Exception>(() =>
                new Invoice(
                    Guid.NewGuid(),
                    "Cliente Teste",
                    "52998224725",
                    valorTotal,
                    1,
                    null
                ));
        }
        #endregion

        #region Deve_Aceitar_Documento_Cliente_Valido

        [Theory]
        [InlineData("52998224725")]
        [InlineData("529.982.247-25")]
        [InlineData("11222333000181")]
        [InlineData("11.222.333/0001-81")]
        public void Deve_Aceitar_Documento_Cliente_Valido(string documento)
        {
            var invoice = new Invoice(
                Guid.NewGuid(),
                "Cliente Teste",
                documento,
                100m,
                1,
                null
            );

            Assert.NotNull(invoice);
        }
        #endregion

        #region Deve_Rejeitar_Documento_Cliente_Invalido

        [Theory]
        [InlineData("")]
        [InlineData("123")]
        [InlineData("11111111111")]
        public void Deve_Rejeitar_Documento_Cliente_Invalido(string documento)
        {
            Assert.Throws<Exception>(() =>
                new Invoice(
                    Guid.NewGuid(),
                    "Cliente Teste",
                    documento,
                    100m,
                    1,
                    null
                ));
        }
        #endregion

        #region Nao_Deve_Permitir_Alterar_Vendedor_Apos_Aprovada

        [Fact]
        public void Nao_Deve_Permitir_Alterar_Vendedor_Apos_Aprovada()
        {
            var invoice = new Invoice(
                Guid.NewGuid(),
                "Cliente Teste",
                "52998224725",
                100m,
                1,
                null
            );

            invoice.Aprovar();

            Assert.Throws<Exception>(() =>
                invoice.AlterarVendedor(Guid.NewGuid()));
        }
        #endregion
    }
}