using Auth.Application.Dtos.Users;
using Auth.Domain.Entities;

namespace Auth.Application.Ports.In
{
    public interface IUsersUseCase
    {
        Task<string> ExecuteUpdateCredentialsAsync(Guid userId, UpdateCredentialsRequest request);
        Task<string> ExecuteDeleteMyAccountAsync(Guid userId);
        Task<UserAllResponse> ExecuteGetUserByIdAsync(Guid userId);
        Task<UsersReponse> ExecuteGetByUsersAsync(int page, int limit);
    }
}
