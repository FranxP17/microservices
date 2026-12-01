using Auth.Domain.Entities;
using Auth.Domain.Ports.Out;
using Auth.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Adapters.Out
{
    public class StatuRepository(UsersDbContext context) : IStatuRepository
    {
        private readonly UsersDbContext _context = context;
        public async Task AddStatus(Status status)
        {
            await _context.Statuses.AddAsync(status);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistByIdAsync(int statusId)
        {
            return await _context.Statuses.AnyAsync(s => s.Id == statusId);
        }

        public Task<IEnumerable<Status>> GetAllAsync()
        {
            return Task.FromResult(_context.Statuses.AsNoTracking().AsEnumerable());
        }

        public Task<Status?> GetByIdAsync(int statusId)
        {
            return _context.Statuses.AsNoTracking().FirstOrDefaultAsync(s => s.Id == statusId);
        }
    }
}
