namespace StudyBuddy.Application.DTOs
{
    public class UserQuizDetailsDto
    {
        public int QuizId { get; set; }
        public string Topic { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public List<QuizQuestionDto> Questions { get; set; } = new();
        
        // Quiz sonucu varsa göster
        public int? QuizResultId { get; set; }
        public int? Score { get; set; }
        public int? TotalQuestions { get; set; }
        public List<QuizResultItemDto>? ResultDetails { get; set; }
    }
}
