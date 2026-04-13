using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.DTOs
{
    public class QuizDto
    {
        public string Question { get; set; }
        public List<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
    }
}
