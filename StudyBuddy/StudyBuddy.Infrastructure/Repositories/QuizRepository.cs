using Microsoft.EntityFrameworkCore;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;
using StudyBuddy.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Infrastructure.Repositories
{
    public class QuizRepository : IQuizRepository
    {
        private readonly AppDbContext _context;

        public QuizRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Quiz> AddAsync(Quiz quiz)
        {
            await _context.Quizzes.AddAsync(quiz);
            await _context.SaveChangesAsync();
            return quiz;
        }

        public async Task<Quiz?> GetByIdAsync(int id)
        {
            return await _context.Quizzes.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Quiz?> GetByIdForUserAsync(int id, int userId)
        {
            return await _context.Quizzes.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        }

        public async Task<List<Quiz>> GetByUserIdAsync(int userId)
        {
            return await _context.Quizzes
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<bool> DeleteForUserAsync(int quizId, int userId)
        {
            var quiz = await _context.Quizzes
                .FirstOrDefaultAsync(x => x.Id == quizId && x.UserId == userId);

            if (quiz == null)
            {
                return false;
            }

            var results = await _context.QuizResults
                .Include(x => x.Items)
                .Where(x => x.QuizId == quizId && x.UserId == userId)
                .ToListAsync();

            if (results.Count > 0)
            {
                var resultItems = results.SelectMany(x => x.Items).ToList();
                if (resultItems.Count > 0)
                {
                    _context.QuizResultItems.RemoveRange(resultItems);
                }

                _context.QuizResults.RemoveRange(results);
            }

            _context.Quizzes.Remove(quiz);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<QuizResult> AddResultAsync(QuizResult result)
        {
            await _context.QuizResults.AddAsync(result);
            await _context.SaveChangesAsync();
            return result;
        }

        public async Task<QuizResult?> GetResultByIdAsync(int quizResultId)
        {
            return await _context.QuizResults
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == quizResultId);
        }

        public async Task<QuizResult?> GetResultByQuizIdAndUserAsync(int quizId, int userId)
        {
            return await _context.QuizResults
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.QuizId == quizId && x.UserId == userId);
        }

        public async Task<List<QuizResult>> GetResultsByUserIdAsync(int userId)
        {
            return await _context.QuizResults
                .Include(x => x.Items)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }
    }
}
