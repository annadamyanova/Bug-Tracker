using BugTracker.Data;
using BugTracker.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BugTracker.Services
{
    public interface IBugsService
    {
        Task<List<Bug>> GetBugsByDateAsync(DateTime date);
        Task AddBugAsync(Bug bug);
        Task UpdateBugStatusAsync(int id, string status);
        Task DeleteBugAsync(int id);
        Task<List<Bug>> GetAllBugsAsync();
    }

    
    public class BugsService : IBugsService
    {
        private readonly AppDbContext _context;

        public BugsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Bug>> GetBugsByDateAsync(DateTime date)
        {
            return await _context.Bugs
                .Where(b => b.DateOfDiscovery.Date == date.Date)
                .ToListAsync();
        }

        public async Task AddBugAsync(Bug bug)
        {
            _context.Bugs.Add(bug);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBugStatusAsync(int id, string status)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug != null)
            {
                bug.Status = status;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteBugAsync(int id)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug != null)
            {
                _context.Bugs.Remove(bug);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Bug>> GetAllBugsAsync()
        {
            return await _context.Bugs.ToListAsync();
        }
    }
}