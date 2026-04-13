namespace StudyBuddy.Application.DTOs
{
    public class UserQuizItemDto
    {
        public int QuizId { get; set; }
        public string Topic { get; set; } = string.Empty;
        public int QuestionCount { get; set; }
        public DateTime CreatedDate { get; set; }
        
        // Quiz sonucu varsa göster
        public int? Score { get; set; }
        public int? TotalQuestions { get; set; }
    }
}
