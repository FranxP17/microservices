namespace Auth.Application.Dtos.Users
{
    public class UpdateCredentialsRequestDto
    {
        public string? Name { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Tel { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
