using Auth.Domain.Entities;

namespace Auth.Domain.Ports.Out
{
    public interface IRoleRepository
    {
        Task<bool> ExistByIdAsync(int roleId);
        Task<Role?> GetByIdAsync(int roleId);
        Task<IEnumerable<Role>> GetAllAsync();
        Task AddRole(Role role);
    }
}
