namespace Auth.Application.Dtos.Users
{
    public class UsersReponseDto
    {
        public int TotalCount { get; set; }
        public List<UserAllResponse> Data { get; set; } = [];
    }

    public class UserAllResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = "";
        public string Name { get; set; } = "";
        public string Username { get; set; } = "";
        public string AvatarUrl { get; set; } = "";
        public string Tel { get; set; } = "";
        public int Role { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
