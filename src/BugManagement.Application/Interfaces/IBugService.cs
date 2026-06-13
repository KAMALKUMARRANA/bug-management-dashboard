using BugManagement.Application.DTOs;
using BugManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BugManagement.Application.Interfaces
{


    public interface IBugService
    {
        Task<IEnumerable<BugDto>> GetAllAsync();
        Task<IEnumerable<BugDto>> GetByStatusAsync(BugStatus status);
        Task<BugDto?> GetByIdAsync(int id);
        Task<BugDto> CreateAsync(CreateBugDto dto);
        Task<BugDto?> UpdateAsync(int id, UpdateBugDto dto);
        Task<bool> DeleteAsync(int id);
        Task<BugSummaryDto> GetSummaryAsync();
    }
}
