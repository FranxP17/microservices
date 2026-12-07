using Auth.Application.Dtos.Auth;

namespace Auth.Application.Ports.In
{
    public interface IAuthUseCase
    {
        Task<string> ExecuteCreateAsync(CreateRequestDto request);
        Task<RegisterStep1ResponseDto> ExecuteRegisterStep1Async(RegisterStep1RequestDto request);
        Task<string> ExecuteRegisterStep2Async(RegisterStep2RequestDto request);
        Task<string> ExecuteRegisterStep3Async(RegisterStep3RequestDto request);
        Task<LoginResponseDto> ExecuteLoginAsync(LoginRequestDto request, ClientInfoDto? client = null);
        Task<(string Email, string Username)> ExecuteEmailAsync(EmailRequestDto request);
        Task<IssuedSessionDto> ExecuteRefreshToken(RefreshTokenRequestDto request, ClientInfoDto? client = null);
        Task<string> ExecuteLogoutAsync(Guid userId, Guid tokenId, DateTime expiresAt);
    }
}
