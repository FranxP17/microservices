namespace Auth.Application.Dtos.Auth
{
    public class RegisterStep2RequestDto
    {
        public required Guid RegistrationId { get; set; }
        public required string Name { get; set; }
        public required string Username { get; set; }
        public long Tel { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
