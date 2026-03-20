namespace Portal.Domain.Validation
{
    public class Cpf
    {
        public string Value { get; private set; }

        public Cpf(string value)
        {
            value = ApenasNumeros(value);

            if (!IsValid(value))
                throw new Exception("CPF inválido");

            Value = value;
        }

        #region Validação completa do CPF - Peguei no ChatGPT

        private string ApenasNumeros(string input)
        {
            return new string(input.Where(char.IsDigit).ToArray());
        }

        private bool IsValid(string cpf)
        {
            if (cpf.Length != 11)
                return false;

            if (cpf.All(c => c == cpf[0]))
                return false;

            var numbers = cpf.Select(c => int.Parse(c.ToString())).ToArray();

            // Primeiro dígito
            var sum1 = 0;
            for (int i = 0; i < 9; i++)
                sum1 += numbers[i] * (10 - i);

            var remainder1 = sum1 % 11;
            var digit1 = remainder1 < 2 ? 0 : 11 - remainder1;

            if (numbers[9] != digit1)
                return false;

            // Segundo dígito
            var sum2 = 0;
            for (int i = 0; i < 10; i++)
                sum2 += numbers[i] * (11 - i);

            var remainder2 = sum2 % 11;
            var digit2 = remainder2 < 2 ? 0 : 11 - remainder2;

            return numbers[10] == digit2;
        }
        #endregion
    }
}
