using Auth.Application.Dtos.Admin;
using Auth.Application.Dtos.Auth;
using Auth.Application.Dtos.Users;

namespace Auth.Application.Ports.In
{
    public interface IAdminUseCase
    {
        Task<string> ExecuteChangeRolAsync(Guid userId, ChangeRolRequest request);
        Task<string> ExecuteChangeStatusAsync(Guid userId, ChangeStatusRequest request);
        Task<UserAllResponse> ExecuteUpdateUserAsync(Guid userId, AdminUpdateUserRequest request);
        Task<UserAllResponse> ExecuteCreateUserAsync(CreateRequest request);
        Task ExecuteDeleteUserAsync(Guid userId);
        Task<int> ExecuteGetTotalUser();
    }
}
