namespace Auth.Domain.ValueObjects
{
    public sealed record FullName
    {
        public string Value { get; }

        private FullName(string value)
        {
            Value = value;
        }

        public static FullName Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre completo es obligatorio");
            }

            var normalized = value.Trim();
            if (normalized.Length < 3 || normalized.Length > 120)
            {
                throw new ArgumentException("El nombre debe tener entre 3 y 120 caracteres");
            }

            return new FullName(normalized);
        }

        public override string ToString() => Value;
    }
}
