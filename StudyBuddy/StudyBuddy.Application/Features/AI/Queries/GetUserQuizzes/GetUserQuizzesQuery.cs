using MediatR;
using StudyBuddy.Application.DTOs;

namespace StudyBuddy.Application.Features.AI.Queries.GetUserQuizzes
{
    public class GetUserQuizzesQuery : IRequest<List<UserQuizItemDto>>
    {
        public int UserId { get; set; }
    }
}
