using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.DTOs
{
    public class QuizResultDto
    {
        public int QuizResultId { get; set; }
        public int QuizId { get; set; }
        public int Total { get; set; }
        public int Score { get; set; }
        public List<QuizResultItemDto> Details { get; set; } = new();
    }
}
