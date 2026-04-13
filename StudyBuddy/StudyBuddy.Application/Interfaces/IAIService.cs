using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Interfaces
{
    public interface IAIService
    {
        Task<string> GenerateLesson(string topic, string level);
        Task<string> GenerateQuiz(string topic, string level, int questionCount, string? userRequest = null);
        Task<string> GenerateChatResponse(string message);
    }
}
