namespace Auth.Application.Dtos.Auth
{
    public class IssuedSession
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public required DateTime RefreshExpiresAt { get; set; }
    }
}
