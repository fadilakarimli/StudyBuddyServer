using StudyBuddy.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Interfaces
{
    public interface IProgressRepository
    {
        Task<Progress> AddAsync(Progress progress);
        Task<List<Progress>> GetByUserIdAsync(int userId);
    }
}
