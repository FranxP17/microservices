using Auth.Domain.Entities;

namespace Auth.Application.Ports.Out
{
    public interface IUserSessionRepository
    {
        Task AddAsync(UserSession session);
        Task<UserSession?> GetByRefreshTokenIdAsync(Guid refreshTokenId);
        Task UpdateAsync(UserSession session);
        Task RevokeAllByUserIdAsync(Guid userId);
    }
}
