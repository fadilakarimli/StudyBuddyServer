using System.Text.Json;
using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.Application.Features.AI.Queries.GetUserQuizzes
{
    public class GetUserQuizzesQueryHandler : IRequestHandler<GetUserQuizzesQuery, List<UserQuizItemDto>>
    {
        private readonly IQuizRepository _quizRepository;

        public GetUserQuizzesQueryHandler(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public async Task<List<UserQuizItemDto>> Handle(GetUserQuizzesQuery request, CancellationToken cancellationToken)
        {
            var quizzes = await _quizRepository.GetByUserIdAsync(request.UserId);
            var results = await _quizRepository.GetResultsByUserIdAsync(request.UserId);

            var resultDict = results
                .GroupBy(x => x.QuizId)
                .ToDictionary(
                    x => x.Key,
                    x => x
                        .OrderByDescending(r => r.CreatedDate)
                        .First());

            return quizzes.Select(x => new UserQuizItemDto
            {
                QuizId = x.Id,
                Topic = x.Topic,
                CreatedDate = x.CreatedDate,
                QuestionCount = GetQuestionCount(x.QuestionsJson),
                Score = resultDict.ContainsKey(x.Id) ? resultDict[x.Id].Score : null,
                TotalQuestions = resultDict.ContainsKey(x.Id) ? resultDict[x.Id].TotalQuestions : null
            }).ToList();
        }

        private static int GetQuestionCount(string questionsJson)
        {
            try
            {
                var questions = JsonSerializer.Deserialize<List<QuizQuestionStorageDto>>(questionsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return questions?.Count ?? 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}
