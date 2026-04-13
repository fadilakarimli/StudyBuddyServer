using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.DTOs
{
    public class QuizResultItemDto
    {
        public string Question { get; set; } = string.Empty;
        public string SelectedAnswer { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
