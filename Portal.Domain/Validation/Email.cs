using System.Text.RegularExpressions;

namespace Portal.Domain.Validation
{
    public class Email
    {
        public string Value { get; private set; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("O email é obrigatório.");

            if (!IsValid(value))
                throw new Exception("Email inválido.");

            Value = value;
        }

        #region Validação Regex que eu copiei do ChatGPT

        private bool IsValid(string email)
        {
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }
        #endregion

        public override string ToString() => Value;
    }
}
