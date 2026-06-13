using BugManagement.Domain.Entities;
using BugManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BugManagement.Application.Interfaces
{
    public interface IBugRepository
    {
        Task<IEnumerable<Bug>> GetAllAsync();
        Task<IEnumerable<Bug>> GetByStatusAsync(BugStatus status);
        Task<Bug?> GetByIdAsync(int id);
        Task<Bug> CreateAsync(Bug bug);
        Task<Bug> UpdateAsync(Bug bug);
        Task<bool> DeleteAsync(int id);
        Task<Dictionary<BugStatus, int>> GetStatusCountsAsync();
    }
}
