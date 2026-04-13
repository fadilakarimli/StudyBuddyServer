using StudyBuddy.Domain.Common;

namespace StudyBuddy.Domain.Entities
{
    public class QuizResult : BaseEntity
    {
        public int UserId { get; set; }

        public int QuizId { get; set; }

        public int Score { get; set; }

        public int TotalQuestions { get; set; }

        public User User { get; set; } = null!;

        public Quiz Quiz { get; set; } = null!;

        public ICollection<QuizResultItem> Items { get; set; } = new List<QuizResultItem>();
    }
}
