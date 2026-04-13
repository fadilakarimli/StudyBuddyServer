using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.Application.Features.AI.Queries.GetQuizResult
{
    public class GetQuizResultQueryHandler : IRequestHandler<GetQuizResultQuery, QuizResultDto>
    {
        private readonly IQuizRepository _quizRepository;

        public GetQuizResultQueryHandler(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public async Task<QuizResultDto> Handle(GetQuizResultQuery request, CancellationToken cancellationToken)
        {
            var result = await _quizRepository.GetResultByQuizIdAndUserAsync(request.QuizId, request.UserId)
                ?? throw new Exception("Quiz sonucu tapılmadı");

            return new QuizResultDto
            {
                QuizResultId = result.Id,
                QuizId = result.QuizId,
                Total = result.TotalQuestions,
                Score = result.Score,
                Details = result.Items
                    .OrderBy(x => x.QuestionIndex)
                    .Select(x => new QuizResultItemDto
                    {
                        Question = x.Question,
                        SelectedAnswer = x.SelectedAnswer,
                        CorrectAnswer = x.CorrectAnswer,
                        IsCorrect = x.IsCorrect
                    }).ToList()
            };
        }
    }
}
