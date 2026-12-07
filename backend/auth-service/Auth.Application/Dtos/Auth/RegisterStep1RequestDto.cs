namespace Auth.Application.Dtos.Auth
{
    public class RegisterStep1RequestDto
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
