using Auth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Ports.Out
{
    public interface IStatuRepository
    {
        Task<bool> ExistByIdAsync(int statusId);
        Task<Status?> GetByIdAsync(int statusId);
        Task<IEnumerable<Status>> GetAllAsync();
        Task AddStatus(Status status);
    }
}
