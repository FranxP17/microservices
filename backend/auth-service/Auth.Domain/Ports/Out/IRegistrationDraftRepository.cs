using Auth.Domain.Entities;

namespace Auth.Domain.Ports.Out
{
    public interface IRegistrationDraftRepository
    {
        Task AddAsync(RegistrationDraft draft);
        Task<RegistrationDraft?> GetByIdAsync(Guid id);
        Task UpdateAsync(RegistrationDraft draft);
        Task DeleteAsync(RegistrationDraft draft);
    }
}
