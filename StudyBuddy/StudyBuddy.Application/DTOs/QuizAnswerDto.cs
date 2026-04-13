using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.DTOs
{
    public class QuizAnswerDto
    {
        public int QuestionIndex { get; set; }
        public string SelectedAnswer { get; set; } = string.Empty;
    }
}
