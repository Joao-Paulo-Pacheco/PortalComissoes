using Portal.Domain.Validation;

namespace Portal.Tests.Domain
{
    public class CpfTests
    {
        #region Deve_Aceitar_Cpf_Valido

        [Theory]
        [InlineData("52998224725")]
        [InlineData("529.982.247-25")]
        public void Deve_Aceitar_Cpf_Valido(string cpfValido)
        {
            var cpf = new Cpf(cpfValido);

            Assert.NotNull(cpf);
            Assert.Equal("52998224725", cpf.Value);
        }
        #endregion

        #region Deve_Rejeitar_Cpf_Invalido

        [Theory]
        [InlineData("")]
        [InlineData("123")]
        [InlineData("11111111111")]
        [InlineData("52998224724")]
        public void Deve_Rejeitar_Cpf_Invalido(string cpfInvalido)
        {
            Assert.Throws<Exception>(() => new Cpf(cpfInvalido));
        }
        #endregion
    }
}