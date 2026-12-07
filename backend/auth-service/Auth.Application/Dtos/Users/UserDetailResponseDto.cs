namespace Auth.Application.Dtos.Users
{
    public class UserDetailResponseDto
    {
        public required Guid Id { get; set; }
        public required string Email { get; set; }
        public required string Name { get; set; }
        public required string Username { get; set; }
        public required string? AvatarUrl { get; set; }
        public required string Role { get; set; }
        public required string Status { get; set; }
        public required string? Tel { get; set; }
    }
}
