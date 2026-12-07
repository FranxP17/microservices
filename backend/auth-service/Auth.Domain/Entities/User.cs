using Auth.Domain.Common;
using Auth.Domain.ValueObjects;

namespace Auth.Domain.Entities
{
    public class User
        (
            Guid id,
            string name,
            string? username,
            string email,
            string password,
            bool is_active,
            string? avatarUrl,
            bool emailConfirmed,
            string? Tel,
            int roleId,
            int statusId,
            DateTime created_at,
            DateTime updated_at
        ) : BaseEntity<Guid>(id)
    {
        public string Name { get; private set; } = name;
        public string Email { get; private set; } = email;
        public string Password { get; private set; } = password;
        public string? Username { get; private set; } = username;
        public bool Is_active { get; private set; } = is_active;
        public string? AvatarUrl { get; private set; } = avatarUrl;
        public bool EmailConfirmed { get; private set; } = emailConfirmed;
        public string? Tel { get; private set; } = Tel;
        public int RoleId { get; private set; } = roleId;
        public int StatusId { get; private set; } = statusId;
        public DateTime Created_at { get; private set; } = created_at;
        public DateTime Updated_at { get; private set; } = updated_at;

        public void UpdateDisplayName(string v)
        {
            this.Name = v;
            Updated_at = DateTime.UtcNow;
        }

        public void UpdateUsername(string username)
        {
            Username = username;
            Updated_at = DateTime.UtcNow;
        }

        public void UpdateEmail(string email)
        {
            Email = email;
            Updated_at = DateTime.UtcNow;
        }

        public void UpdatePassword(string passwordHash)
        {
            Password = passwordHash;
            Updated_at = DateTime.UtcNow;
        }

        public void UpdateTel(string v)
        {
            this.Tel = v;
            Updated_at = DateTime.UtcNow;
        }

        public void UpdateAvatarUrl(string v)
        {
            AvatarUrl = v;
            Updated_at = DateTime.UtcNow;
        }

        public void UpdateRol(int roleId)
        {
            this.RoleId = roleId;
            Updated_at = DateTime.UtcNow;
        }

        public void UpdateStatus(int statusId)
        {
            this.StatusId = statusId;
            Updated_at = DateTime.UtcNow;
        }
    }
}
