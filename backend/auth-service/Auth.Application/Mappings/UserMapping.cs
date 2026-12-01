using Auth.Application.Dtos.Auth;
using Auth.Application.Dtos.Users;
using Auth.Domain.Entities;
using Auth.Domain.ValueObjects;

namespace Auth.Application.Mappings
{
    public static class UserMapping
    {
        public static UserAllResponse ToResponse(User user)
        {
            return new UserAllResponse
            {
                Id = user.Id,
                Email = user.Email,
                Name = user.Name ?? "",
                AvatarUrl = user.AvatarUrl ?? "",
                Tel = user.Tel ?? "",
                Role = user.RoleId,
                Status = user.StatusId,
                CreatedAt = user.Created_at,
                UpdatedAt = user.Updated_at
            };
        }
    }
}
