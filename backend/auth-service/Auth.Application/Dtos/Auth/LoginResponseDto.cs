using Auth.Domain.ValueObjects;

namespace Auth.Application.Dtos.Auth
{
    public class LoginResponseDto
    {
        public required Guid UserId { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public required DateTime RefreshExpiresAt { get; set; }
    }
}