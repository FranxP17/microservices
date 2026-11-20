using Auth.Application.Dtos.Users;

namespace Auth.Application.Mappings
{
    public static class AuthMapping
    {
        public static UserResponse ToResponse(this string message)
        {
            return new UserResponse
            {
                Message = message
            };
        }
    }
}
