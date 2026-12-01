using Auth.Application.Ports.Out;
using Auth.Domain.Entities;
using Auth.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Adapters.Out
{
    public class UserSessionRepository(UsersDbContext context) : IUserSessionRepository
    {
        private readonly UsersDbContext _context = context;

        public async Task AddAsync(UserSession session)
        {
            await _context.UserSessions.AddAsync(session);
            await _context.SaveChangesAsync();
        }

        public Task<UserSession?> GetByRefreshTokenIdAsync(Guid refreshTokenId)
        {
            return _context.UserSessions.FirstOrDefaultAsync(s => s.Refresh_token_id == refreshTokenId && s.Revoked_at == null);
        }

        public async Task UpdateAsync(UserSession session)
        {
            _context.UserSessions.Update(session);
            await _context.SaveChangesAsync();
        }

        public async Task RevokeAllByUserIdAsync(Guid userId)
        {
            await _context.UserSessions
                .Where(s => s.User_id == userId && s.Revoked_at == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(s => s.Revoked_at, DateTime.UtcNow)
                    .SetProperty(s => s.Last_activity_at, DateTime.UtcNow));
        }
    }
}
