using BugManagement.Application.DTOs;
using BugManagement.Application.Interfaces;
using BugManagement.Domain.Entities;
using BugManagement.Domain.Enums;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace BugManagement.Application.Services
{
  


    public class BugService : IBugService
    {
        private readonly IBugRepository _repository;
        private readonly ILogger<BugService> _logger;

        public BugService(IBugRepository repository, ILogger<BugService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<BugDto>> GetAllAsync()
        {
            var bugs = await _repository.GetAllAsync();
            return bugs.Select(MapToDto);
        }

        public async Task<IEnumerable<BugDto>> GetByStatusAsync(BugStatus status)
        {
            var bugs = await _repository.GetByStatusAsync(status);
            return bugs.Select(MapToDto);
        }

        public async Task<BugDto?> GetByIdAsync(int id)
        {
            var bug = await _repository.GetByIdAsync(id);
            return bug is null ? null : MapToDto(bug);
        }

        public async Task<BugDto> CreateAsync(CreateBugDto dto)
        {
            var bug = new Bug
            {
                Title = dto.Title,
                Description = dto.Description,
                ReportedBy = dto.ReportedBy,
                AssignedTo = dto.AssignedTo,
                Status = dto.Status,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repository.CreateAsync(bug);
            _logger.LogInformation("Bug created: Id={Id}, Title={Title}", created.Id, created.Title);
            return MapToDto(created);
        }

        public async Task<BugDto?> UpdateAsync(int id, UpdateBugDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing is null)
            {
                _logger.LogWarning("Bug not found for update: Id={Id}", id);
                return null;
            }

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.ReportedBy = dto.ReportedBy;
            existing.AssignedTo = dto.AssignedTo;
            existing.Status = dto.Status;
            existing.UpdatedAt = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);
            _logger.LogInformation("Bug updated: Id={Id}, Status={Status}", updated.Id, updated.Status);
            return MapToDto(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (result)
                _logger.LogInformation("Bug deleted: Id={Id}", id);
            else
                _logger.LogWarning("Bug not found for delete: Id={Id}", id);
            return result;
        }

        public async Task<BugSummaryDto> GetSummaryAsync()
        {
            var counts = await _repository.GetStatusCountsAsync();

            return new BugSummaryDto
            {
                Total = counts.Values.Sum(),
                Open = counts.GetValueOrDefault(BugStatus.Open),
                WorkInProgress = counts.GetValueOrDefault(BugStatus.WorkInProgress),
                Hold = counts.GetValueOrDefault(BugStatus.Hold),
                Closed = counts.GetValueOrDefault(BugStatus.Closed),
                Rejected = counts.GetValueOrDefault(BugStatus.Rejected)
            };
        }

        // ─── Private helper: entity → DTO ─────────────────────────────────────────
        private static BugDto MapToDto(Bug bug) => new()
        {
            Id = bug.Id,
            Title = bug.Title,
            Description = bug.Description,
            ReportedBy = bug.ReportedBy,
            AssignedTo = bug.AssignedTo,
            // Convert enum to readable label: WorkInProgress → "Work In Progress"
            Status = FormatStatus(bug.Status),
            StatusId = (int)bug.Status,
            CreatedAt = bug.CreatedAt,
            UpdatedAt = bug.UpdatedAt
        };

        private static string FormatStatus(BugStatus status) => status switch
        {
            BugStatus.Open => "Open",
            BugStatus.WorkInProgress => "Work In Progress",
            BugStatus.Hold => "Hold",
            BugStatus.Closed => "Closed",
            BugStatus.Rejected => "Rejected",
            _ => status.ToString()
        };
    }
}
