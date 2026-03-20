using Portal.Domain.Entities.Vendedores;

namespace Portal.Tests.Domain
{
    public class VendedorTests
    {
        #region Deve_Criar_Vendedor_Valido

        [Fact]
        public void Deve_Criar_Vendedor_Valido()
        {
            var vendedor = new Vendedor(
                "João Paulo",
                "52998224725",
                "joao@email.com",
                "48999999999",
                10m
            );

            Assert.Equal("João Paulo", vendedor.NomeCompleto);
            Assert.Equal(10m, vendedor.PercentualComissao);
            Assert.True(vendedor.Ativo);
        }
        #endregion

        #region Deve_Rejeitar_Cpf_Invalido

        [Theory]
        [InlineData("12345")]
        [InlineData("11111111111")]
        public void Deve_Rejeitar_Cpf_Invalido(string cpf)
        {
            Assert.Throws<Exception>(() =>
                new Vendedor(
                    "João Paulo",
                    cpf,
                    "joao@email.com",
                    "48999999999",
                    10
                ));
        }
        #endregion

        #region Deve_Rejeitar_Email_Invalido

        [Theory]
        [InlineData("joao.com")]
        [InlineData("jamesbond@")]
        public void Deve_Rejeitar_Email_Invalido(string email)
        {
            Assert.Throws<Exception>(() =>
                new Vendedor(
                    "João Paulo",
                    "98765432100",
                    email,
                    "48999999999",
                    10
                ));
        }
        #endregion

        #region Deve_Rejeitar_Percentual_Comissao_Invalido

        [Theory]
        [InlineData(-1)]
        [InlineData(15.01)]
        [InlineData(20)]
        public void Deve_Rejeitar_Percentual_Comissao_Invalido(decimal percentual)
        {
            Assert.Throws<Exception>(() =>
                new Vendedor(
                    "João Paulo",
                    "52998224725",
                    "joao@email.com",
                    "48999999999",
                    percentual
                ));
        }
        #endregion

        #region Deve_Aceitar_Percentual_Comissao_Valido

        [Theory]
        [InlineData(0)]
        [InlineData(5)]
        [InlineData(15)]
        public void Deve_Aceitar_Percentual_Comissao_Valido(decimal percentual)
        {
            var vendedor = new Vendedor(
                "João Paulo",
                "52998224725",
                "joao@email.com",
                "48999999999",
                percentual
            );

            Assert.Equal(percentual, vendedor.PercentualComissao);
        }
        #endregion

        #region Deve_Rejeitar_Nome_Obrigatorio

        [Fact]
        public void Deve_Rejeitar_Nome_Obrigatorio()
        {
            Assert.Throws<Exception>(() =>
                new Vendedor(
                    "",
                    "52998224725",
                    "joao@email.com",
                    "48999999999",
                    10m
                ));
        }
        #endregion

        #region Deve_Rejeitar_Nome_Com_Mais_De_200_Caracteres

        [Fact]
        public void Deve_Rejeitar_Nome_Com_Mais_De_200_Caracteres()
        {
            var nome = new string('A', 201);

            Assert.Throws<Exception>(() =>
                new Vendedor(
                    nome,
                    "52998224725",
                    "joao@email.com",
                    "48999999999",
                    10m
                ));
        }
        #endregion
    }
}