using Auth.Application.Ports.Out;
using Auth.Domain.Entities;
using Auth.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Adapters.Out
{
    public class RefreshTokenRepository(UsersDbContext context) : IRefreshTokenRepository
    {
        private readonly UsersDbContext _context = context;

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token_hash == token);
        }

        public async Task AddAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Update(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task RevokeAllByUserIdAsync(Guid userId)
        {
            await _context.RefreshTokens
                .Where(t => t.User_id == userId && t.Expires_at > DateTime.UtcNow)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.Revoked_at, DateTime.UtcNow));
        }
    }
}
