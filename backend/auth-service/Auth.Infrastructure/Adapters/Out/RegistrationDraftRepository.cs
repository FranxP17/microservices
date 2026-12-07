using Auth.Domain.Entities;
using Auth.Domain.Ports.Out;
using Auth.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Adapters.Out
{
    public class RegistrationDraftRepository(UsersDbContext context) : IRegistrationDraftRepository
    {
        private readonly UsersDbContext _context = context;

        public async Task AddAsync(RegistrationDraft draft)
        {
            await _context.RegistrationDrafts.AddAsync(draft);
            await _context.SaveChangesAsync();
        }

        public Task<RegistrationDraft?> GetByIdAsync(Guid id)
        {
            return _context.RegistrationDrafts.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(RegistrationDraft draft)
        {
            _context.RegistrationDrafts.Update(draft);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(RegistrationDraft draft)
        {
            _context.RegistrationDrafts.Remove(draft);
            await _context.SaveChangesAsync();
        }
    }
}
