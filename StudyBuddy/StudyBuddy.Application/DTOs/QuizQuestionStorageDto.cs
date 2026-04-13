using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.DTOs
{
    public class QuizQuestionStorageDto : QuizQuestionDto
    {
        public string CorrectAnswer { get; set; } = string.Empty;
    }
}
