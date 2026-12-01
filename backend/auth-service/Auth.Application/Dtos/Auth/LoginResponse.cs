using Auth.Domain.ValueObjects;

namespace Auth.Application.Dtos.Auth
{
    public class LoginResponse
    {
        public required Guid UserId { get; set; }
        public required string Name { get; set; }
        public required Email Email { get; set; }
        public required string Role { get; set; }
        public required string AccessToken { get; set; }
    }
}