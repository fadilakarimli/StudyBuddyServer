using MediatR;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Features.AI.Queries.GetQuizResult
{
    public class GetQuizResultQuery : IRequest<QuizResultDto>
    {
        public int UserId { get; set; }
        public int QuizId { get; set; }
    }
}
