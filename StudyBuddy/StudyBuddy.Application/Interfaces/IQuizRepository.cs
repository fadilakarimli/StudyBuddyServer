using StudyBuddy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Interfaces
{
    public interface IQuizRepository
    {
        Task<Quiz> AddAsync(Quiz quiz);
        Task<Quiz?> GetByIdAsync(int id);
        Task<Quiz?> GetByIdForUserAsync(int id, int userId);
        Task<List<Quiz>> GetByUserIdAsync(int userId);
        Task<bool> DeleteForUserAsync(int quizId, int userId);
        
        Task<QuizResult> AddResultAsync(QuizResult result);
        Task<QuizResult?> GetResultByIdAsync(int quizResultId);
        Task<QuizResult?> GetResultByQuizIdAndUserAsync(int quizId, int userId);
        Task<List<QuizResult>> GetResultsByUserIdAsync(int userId);
    }
}
