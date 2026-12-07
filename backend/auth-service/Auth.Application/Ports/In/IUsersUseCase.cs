using Auth.Application.Dtos.Users;
using Auth.Domain.Entities;

namespace Auth.Application.Ports.In
{
    public interface IUsersUseCase
    {
        Task<string> ExecuteUpdateCredentialsAsync(Guid userId, UpdateCredentialsRequestDto request);
        Task<string> ExecuteDeleteMyAccountAsync(Guid userId);
        Task<UserAllResponse> ExecuteGetUserByIdAsync(Guid userId);
        Task<UsersReponseDto> ExecuteGetByUsersAsync(int page, int limit);
    }
}
