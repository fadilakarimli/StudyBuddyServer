using MediatR;

namespace StudyBuddy.Application.Features.AI.Commands.DeleteQuiz
{
    public class DeleteQuizCommand : IRequest<bool>
    {
        public int UserId { get; set; }
        public int QuizId { get; set; }
    }
}
