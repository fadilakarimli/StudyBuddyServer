using StudyBuddy.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Domain.Entities
{
    public class Progress : BaseEntity
    {
        public int UserId { get; set; }
        public string Topic { get; set; } = string.Empty;
        public int Score { get; set; }
        public int TotalQuestions { get; set; } // yeni
        public string Level { get; set; } = string.Empty; // yeni
        public User User { get; set; } = null!;
    }
}
