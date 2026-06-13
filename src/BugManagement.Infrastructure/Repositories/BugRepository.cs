using BugManagement.Application.Interfaces;
using BugManagement.Domain.Entities;
using BugManagement.Domain.Enums;
using BugManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BugManagement.Infrastructure.Repositories
{

    public class BugRepository : IBugRepository
    {
        private readonly AppDbContext _context;

        public BugRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Bug>> GetAllAsync()
     => await _context.Bugs
                      .OrderByDescending(b => b.CreatedAt)
                      .ToListAsync<Bug>();

        public async Task<IEnumerable<Bug>> GetByStatusAsync(BugStatus status)
            => await _context.Bugs
                             .Where(b => b.Status == status)
                             .OrderByDescending(b => b.CreatedAt)
                             .ToListAsync<Bug>();

        public async Task<Bug?> GetByIdAsync(int id)
            => await _context.Bugs.FindAsync(id);

        public async Task<Bug> CreateAsync(Bug bug)
        {
            _context.Bugs.Add(bug);
            await _context.SaveChangesAsync();
            return bug;
        }

        public async Task<Bug> UpdateAsync(Bug bug)
        {
            _context.Bugs.Update(bug);
            await _context.SaveChangesAsync();
            return bug;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug is null) return false;

            _context.Bugs.Remove(bug);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Single DB query — groups by Status and counts.
        /// Much more efficient than loading all bugs and counting in memory.
        /// </summary>
        public async Task<Dictionary<BugStatus, int>> GetStatusCountsAsync()
            => await _context.Bugs
                             .GroupBy(b => b.Status)
                             .Select(g => new { Status = g.Key, Count = g.Count() })
                             .ToDictionaryAsync(x => x.Status, x => x.Count);
    }
}
