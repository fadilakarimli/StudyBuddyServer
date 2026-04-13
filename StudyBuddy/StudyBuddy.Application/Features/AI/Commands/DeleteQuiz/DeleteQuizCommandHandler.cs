using MediatR;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.Application.Features.AI.Commands.DeleteQuiz
{
    public class DeleteQuizCommandHandler : IRequestHandler<DeleteQuizCommand, bool>
    {
        private readonly IQuizRepository _quizRepository;

        public DeleteQuizCommandHandler(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public async Task<bool> Handle(DeleteQuizCommand request, CancellationToken cancellationToken)
        {
            return await _quizRepository.DeleteForUserAsync(request.QuizId, request.UserId);
        }
    }
}
