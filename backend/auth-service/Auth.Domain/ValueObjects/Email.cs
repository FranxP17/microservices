namespace Auth.Domain.ValueObjects
{
    public class Email
    {
        public string Value { get; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El correo es obligatorio");
            }
            Value = value.Trim().ToLowerInvariant();
        }
    }
}
