using Auth.Application.Dtos.Admin;
using Auth.Application.Dtos.Auth;
using Auth.Application.Dtos.Users;

namespace Auth.Application.Ports.In
{
    public interface IAdminUseCase
    {
        Task<string> ExecuteChangeRolAsync(Guid userId, ChangeRolRequestDto request);
        Task<string> ExecuteChangeStatusAsync(Guid userId, ChangeStatusRequestDto request);
        Task<UserAllResponse> ExecuteUpdateUserAsync(Guid userId, AdminUpdateUserRequestDto request);
        Task<UserAllResponse> ExecuteCreateUserAsync(CreateRequestDto request);
        Task ExecuteDeleteUserAsync(Guid userId);
        Task<int> ExecuteGetTotalUser();
    }
}
