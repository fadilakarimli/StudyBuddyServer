using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.Progress.Commands.SaveProgress
{
    public class SaveProgressCommand : IRequest<int>
    {
        public int UserId { get; set; }
        public string Topic { get; set; } = string.Empty;
        public int Score { get; set; }
        public int TotalQuestions { get; set; } // yeni
        public string Level { get; set; } = string.Empty; // yeni
    }
}
