using Auth.Domain.Entities;

namespace Auth.Domain.Ports.Out
{
    public interface IUserPreferenceRepository
    {
        Task AddAsync(UserPreference preference);
    }
}
