namespace Auth.Application.Dtos.Auth
{
    public class IssuedSessionDto
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public required DateTime RefreshExpiresAt { get; set; }
    }
}
