using Auth.Application.Ports.Out;
using Auth.Domain.Entities;
using Auth.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Auth.Infrastructure.Adapters.Out
{
    public class RefreshTokenRepository(UsersDbContext context) : IRefreshTokenRepository
    {
        private readonly UsersDbContext _context = context;

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            var tokenHash = HashToken(token);
            var storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token_hash == tokenHash);
            if (storedToken is not null)
                return storedToken;

            // Upgrade tokens issued before hashing at rest was introduced.
            storedToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.Token_hash == token);
            if (storedToken is not null)
            {
                storedToken.Token_hash = tokenHash;
                await _context.SaveChangesAsync();
            }

            return storedToken;
        }

        public async Task AddAsync(RefreshToken refreshToken)
        {
            var tokenHash = HashToken(refreshToken.Token_hash);
            var storedToken = new RefreshToken(
                refreshToken.Id,
                refreshToken.User_id,
                tokenHash,
                refreshToken.Expires_at,
                refreshToken.Revoked_at,
                refreshToken.Created_at);
            await _context.RefreshTokens.AddAsync(storedToken);
            await _context.SaveChangesAsync();
        }

        private static string HashToken(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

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
