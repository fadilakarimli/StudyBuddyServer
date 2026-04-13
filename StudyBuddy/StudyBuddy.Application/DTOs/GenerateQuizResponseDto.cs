using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.DTOs
{
    public class GenerateQuizResponseDto
    {
        public int QuizId { get; set; }
        public List<QuizQuestionDto> Questions { get; set; } = new();
    }

}
