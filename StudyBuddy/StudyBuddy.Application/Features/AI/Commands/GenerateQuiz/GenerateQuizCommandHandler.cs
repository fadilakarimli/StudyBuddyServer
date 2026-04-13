using System.Text.Json;
using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Features.AI.Commands.GenerateQuiz
{
    public class GenerateQuizCommandHandler : IRequestHandler<GenerateQuizCommand, GenerateQuizResponseDto>
    {
        private readonly IAIService _aiService;
        private readonly IQuizRepository _quizRepository;

        public GenerateQuizCommandHandler(IAIService aiService, IQuizRepository quizRepository)
        {
            _aiService = aiService;
            _quizRepository = quizRepository;
        }

        public async Task<GenerateQuizResponseDto> Handle(GenerateQuizCommand request, CancellationToken cancellationToken)
        {
            var raw = await _aiService.GenerateQuiz(
                request.Topic,
                request.Level,
                request.QuestionCount,
                request.Request);

            var clean = ExtractJsonArray(raw);

            List<QuizQuestionStorageDto>? quizList;
            try
            {
                quizList = JsonSerializer.Deserialize<List<QuizQuestionStorageDto>>(
                    clean,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch (Exception ex)
            {
                throw new Exception($"Quiz JSON parse failed: {ex.Message}. Raw: {raw}");
            }

            if (quizList == null || quizList.Count == 0)
            {
                throw new Exception($"Quiz is empty. Raw: {raw}");
            }

            var quizEntity = new Quiz
            {
                UserId = request.UserId,
                Topic = request.Topic,
                QuestionsJson = JsonSerializer.Serialize(quizList)
            };

            quizEntity = await _quizRepository.AddAsync(quizEntity);

            return new GenerateQuizResponseDto
            {
                QuizId = quizEntity.Id,
                Questions = quizList.Select(x => new QuizQuestionDto
                {
                    Question = x.Question,
                    Options = x.Options
                }).ToList()
            };
        }

        private static string ExtractJsonArray(string raw)
        {
            var text = raw.Replace("```json", "").Replace("```", "").Trim();

            var start = text.IndexOf('[');
            var end = text.LastIndexOf(']');

            if (start >= 0 && end > start)
            {
                return text.Substring(start, end - start + 1);
            }

            return text;
        }
    }
}