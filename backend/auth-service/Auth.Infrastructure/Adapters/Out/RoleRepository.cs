using Auth.Domain.Entities;
using Auth.Domain.Ports.Out;
using Auth.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Auth.Infrastructure.Adapters.Out
{
    public class RoleRepository(UsersDbContext context) : IRoleRepository
    {
        private readonly UsersDbContext _context = context;

        public async Task AddRole(Role role)
        {
            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistByIdAsync(int roleId)
        {
            return await _context.Roles.AsNoTracking().AnyAsync(r => r.Id == roleId);
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            return await _context.Roles.AsNoTracking().ToListAsync();
        }

        public async Task<Role?> GetByIdAsync(int roleId)
        {
            return await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Id == roleId);
        }
    }
}
