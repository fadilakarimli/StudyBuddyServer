using System.Text.Json;
using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.Application.Features.AI.Queries.GetUserQuizById
{
    public class GetUserQuizByIdQueryHandler : IRequestHandler<GetUserQuizByIdQuery, UserQuizDetailsDto>
    {
        private readonly IQuizRepository _quizRepository;

        public GetUserQuizByIdQueryHandler(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public async Task<UserQuizDetailsDto> Handle(GetUserQuizByIdQuery request, CancellationToken cancellationToken)
        {
            var quiz = await _quizRepository.GetByIdForUserAsync(request.QuizId, request.UserId)
                ?? throw new Exception("Quiz tapilmadi");

            var storedQuestions = JsonSerializer.Deserialize<List<QuizQuestionStorageDto>>(
                quiz.QuestionsJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<QuizQuestionStorageDto>();

            var quizDetails = new UserQuizDetailsDto
            {
                QuizId = quiz.Id,
                Topic = quiz.Topic,
                CreatedDate = quiz.CreatedDate,
                Questions = storedQuestions.Select(x => new QuizQuestionDto
                {
                    Question = x.Question,
                    Options = x.Options
                }).ToList()
            };

            // Kullanıcının bu quiz için bir sonucu varsa, sonucu da geri dön
            var result = await _quizRepository.GetResultByQuizIdAndUserAsync(request.QuizId, request.UserId);
            if (result != null)
            {
                quizDetails.QuizResultId = result.Id;
                quizDetails.Score = result.Score;
                quizDetails.TotalQuestions = result.TotalQuestions;
                quizDetails.ResultDetails = result.Items
                    .OrderBy(x => x.QuestionIndex)
                    .Select(x => new QuizResultItemDto
                    {
                        Question = x.Question,
                        SelectedAnswer = x.SelectedAnswer,
                        CorrectAnswer = x.CorrectAnswer,
                        IsCorrect = x.IsCorrect
                    }).ToList();
            }

            return quizDetails;
        }
    }
}
