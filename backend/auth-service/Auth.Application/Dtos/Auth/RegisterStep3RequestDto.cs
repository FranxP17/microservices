namespace Auth.Application.Dtos.Auth
{
    public class RegisterStep3RequestDto
    {
        public required Guid RegistrationId { get; set; }
        public required string Theme { get; set; }
        public required string Accent { get; set; }
        public required string Ajuste { get; set; }
    }
}
