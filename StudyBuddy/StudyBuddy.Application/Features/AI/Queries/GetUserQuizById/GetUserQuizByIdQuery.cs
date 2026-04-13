using MediatR;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Features.AI.Queries.GetUserQuizById
{
    public class GetUserQuizByIdQuery : IRequest<UserQuizDetailsDto>
    {
        public int UserId { get; set; }
        public int QuizId { get; set; }
    }
}
