namespace Auth.Application.Dtos.Auth
{
    public class CreateRequestDto
    {
        public required string Name { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public long Tel { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
