namespace Portal.Domain.Validation
{
    //ESTA VALIDAÇÃO DO CNPJ EU COPIEI DO CHATGPT

    public class Cnpj
    {
        public string Value { get; private set; }

        public Cnpj(string value)
        {
            value = ApenasNumeros(value);

            if (!IsValid(value))
                throw new Exception("CNPJ inválido");

            Value = value;
        }

        private string ApenasNumeros(string input)
        {
            return new string(input.Where(char.IsDigit).ToArray());
        }

        public static bool IsValid(string cnpj)
        {
            // Remove caracteres não numéricos
            cnpj = new string(cnpj.Where(char.IsDigit).ToArray());

            // CNPJ deve ter 14 dígitos e não pode ser uma sequência repetida
            if (cnpj.Length != 14 || IsSequence(cnpj))
                return false;

            int[] multiplicador1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            string semente = cnpj.Substring(0, 12);

            // Cálculo do primeiro dígito
            string digito = CalcularDigito(semente, multiplicador1);

            // Cálculo do segundo dígito
            digito += CalcularDigito(semente + digito, multiplicador2);

            return cnpj.EndsWith(digito);
        }

        private static string CalcularDigito(string trecho, int[] multiplicadores)
        {
            int soma = 0;
            for (int i = 0; i < multiplicadores.Length; i++)
                soma += int.Parse(trecho[i].ToString()) * multiplicadores[i];

            int resto = soma % 11;
            return (resto < 2 ? 0 : 11 - resto).ToString();
        }

        private static bool IsSequence(string cnpj)
        {
            return cnpj.All(c => c == cnpj[0]);
        }
    }
}
