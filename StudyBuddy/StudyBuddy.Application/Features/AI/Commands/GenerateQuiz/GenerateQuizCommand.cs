using MediatR;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Features.AI.Commands.GenerateQuiz
{
    public class GenerateQuizCommand : IRequest<GenerateQuizResponseDto>
    {
        public int UserId { get; set; }
        public string Topic { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public int QuestionCount { get; set; } = 3;
        public string? Request { get; set; }
    }
}
