namespace Auth.Domain.ValueObjects
{
    public sealed record PhoneNumber
    {
        public string Value { get; }

        private PhoneNumber(string number)
        {
            Value = number;
        }

        public static PhoneNumber Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El numero telefonico es obligatorio.");
            }

            var normalized = value.Trim();
            var digits = normalized
                .Replace("+", "")
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("(", "")
                .Replace(")", "");

            if (digits.Length < 7 || digits.Length > 15 || !digits.All(char.IsDigit))
            {
                throw new ArgumentException("El numero telefonico no tiene un formato valido");
            }

            return new PhoneNumber(normalized);
        }

        public override string ToString() => Value;
    }
}
