using Auth.Application.Dtos.Auth;
using Auth.Application.Dtos.Users;

namespace Auth.Application.Ports.In
{
    public interface IAuthUseCase
    {
        Task<string> ExecuteCreateAsync(CreateRequest request);
        Task<LoginResponse> ExecuteLoginAsync(LoginRequest request);
        Task<string> ExecuteLogoutAsync(Guid userId, Guid tokenId, DateTime expiresAt);
    }
}
