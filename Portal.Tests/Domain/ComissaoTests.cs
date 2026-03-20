using Portal.Domain.Entities.Comissoes;

namespace Portal.Tests.Domain
{
    public class ComissaoTests
    {
        #region Deve_Calcular_Comissao_Corretamente

        [Fact]
        public void Deve_Calcular_Comissao_Corretamente()
        {
            var comissao = new Comissao(Guid.NewGuid(), 1000m, 10m);

            Assert.Equal(1000m, comissao.ValorBase);
            Assert.Equal(10m, comissao.PercentualAplicado);
            Assert.Equal(100m, comissao.ValorComissao);
        }
        #endregion

        #region Deve_Arredondar_Comissao_Corretamente

        [Fact]
        public void Deve_Arredondar_Comissao_Corretamente()
        {
            var comissao = new Comissao(Guid.NewGuid(), 333.33m, 10m);

            Assert.Equal(33.33m, comissao.ValorComissao);
        }
        #endregion

        #region Deve_Calcular_Comissao_Com_Diferentes_Percentuais

        [Theory]
        [InlineData(1000, 5, 50)]
        [InlineData(1000, 10, 100)]
        [InlineData(1000, 15, 150)]
        [InlineData(250.75, 8, 20.06)]
        public void Deve_Calcular_Comissao_Com_Diferentes_Percentuais(
            decimal valorBase,
            decimal percentual,
            decimal valorEsperado)
        {
            var comissao = new Comissao(Guid.NewGuid(), valorBase, percentual);

            Assert.Equal(valorEsperado, comissao.ValorComissao);
        }
        #endregion
    }
}