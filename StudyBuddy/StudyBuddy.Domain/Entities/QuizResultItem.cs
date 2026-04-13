using StudyBuddy.Domain.Common;

namespace StudyBuddy.Domain.Entities
{
    public class QuizResultItem : BaseEntity
    {
        public int QuizResultId { get; set; }

        public int QuestionIndex { get; set; }

        public string Question { get; set; } = string.Empty;

        public string SelectedAnswer { get; set; } = string.Empty;

        public string CorrectAnswer { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public QuizResult QuizResult { get; set; } = null!;
    }
}
