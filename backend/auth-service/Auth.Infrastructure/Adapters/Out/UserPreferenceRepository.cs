using Auth.Domain.Entities;
using Auth.Domain.Ports.Out;
using Auth.Infrastructure.Persistence.Context;

namespace Auth.Infrastructure.Adapters.Out
{
    public class UserPreferenceRepository(UsersDbContext context) : IUserPreferenceRepository
    {
        private readonly UsersDbContext _context = context;

        public async Task AddAsync(UserPreference preference)
        {
            await _context.UserPreferences.AddAsync(preference);
            await _context.SaveChangesAsync();
        }
    }
}
