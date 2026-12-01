using Auth.Application.Dtos.Auth;

namespace Auth.Application.Ports.In
{
    public interface IAuthUseCase
    {
        Task<string> ExecuteCreateAsync(CreateRequest request);
        Task<LoginResponse> ExecuteLoginAsync(LoginRequest request);
        Task<IssuedSession> ExecuteRefreshToken(RefreshTokenRequest request, ClientInfo? client = null);
        Task<string> ExecuteLogoutAsync(Guid userId, Guid tokenId, DateTime expiresAt);
    }
}
