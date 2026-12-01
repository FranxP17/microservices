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

            if (!System.Net.Mail.MailAddress.TryCreate(value, out var address) || !string.Equals(address.Address, value.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("El correo electronico no es valido.");
            }
            Value = address.Address.ToLowerInvariant();
        }
    }
}
