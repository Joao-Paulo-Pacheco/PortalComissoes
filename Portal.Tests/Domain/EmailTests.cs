using Portal.Domain.Validation;

namespace Portal.Tests.Domain
{
    public class EmailTests
    {
        #region Deve_Aceitar_Email_Valido

        [Theory]
        [InlineData("teste@email.com")]
        [InlineData("joao.paulo@empresa.com.br")]
        public void Deve_Aceitar_Email_Valido(string emailValido)
        {
            var email = new Email(emailValido);

            Assert.NotNull(email);
            Assert.Equal(emailValido.Trim().ToLower(), email.Value);
        }
        #endregion

        #region Deve_Rejeitar_Email_Invalido

        [Theory]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("teste@")]
        [InlineData("@dominio.com")]
        public void Deve_Rejeitar_Email_Invalido(string emailInvalido)
        {
            Assert.Throws<Exception>(() => new Email(emailInvalido));
        }
        #endregion
    }
}