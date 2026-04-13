using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Infrastructure.Repositories
{
    public class ProgressRepository : IProgressRepository
    {
        private readonly AppDbContext _context;

        public ProgressRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Progress> AddAsync(Progress progress)
        {
            await _context.Progresses.AddAsync(progress);
            await _context.SaveChangesAsync();
            return progress;
        }

        public async Task<List<Progress>> GetByUserIdAsync(int userId)
        {
            return await _context.Progresses
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }
    }
}