using System.Text.Json;
using MediatR;
using StudyBuddy.Application.DTOs;
using StudyBuddy.Application.Interfaces;
using StudyBuddy.Domain.Entities;

namespace StudyBuddy.Application.Features.AI.Commands.SubmitQuiz
{
    public class SubmitQuizCommandHandler : IRequestHandler<SubmitQuizCommand, QuizResultDto>
    {
        private readonly IQuizRepository _quizRepository;

        public SubmitQuizCommandHandler(IQuizRepository quizRepository)
        {
            _quizRepository = quizRepository;
        }

        public async Task<QuizResultDto> Handle(SubmitQuizCommand request, CancellationToken cancellationToken)
        {
            var quiz = await _quizRepository.GetByIdForUserAsync(request.QuizId, request.UserId)
                ?? throw new Exception("Quiz tapılmadı");

            var storedQuestions = JsonSerializer.Deserialize<List<QuizQuestionStorageDto>>(
                quiz.QuestionsJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<QuizQuestionStorageDto>();

            var result = new QuizResultDto
            {
                QuizId = quiz.Id,
                Total = storedQuestions.Count
            };

            var resultItems = new List<QuizResultItem>();

            for (var i = 0; i < storedQuestions.Count; i++)
            {
                var question = storedQuestions[i];
                var selected = request.Answers.FirstOrDefault(x => x.QuestionIndex == i)?.SelectedAnswer ?? string.Empty;

                var isCorrect = string.Equals(
                    selected.Trim(),
                    question.CorrectAnswer.Trim(),
                    StringComparison.OrdinalIgnoreCase);

                if (isCorrect)
                {
                    result.Score++;
                }

                var resultItem = new QuizResultItem
                {
                    QuestionIndex = i,
                    Question = question.Question,
                    SelectedAnswer = selected,
                    CorrectAnswer = question.CorrectAnswer,
                    IsCorrect = isCorrect
                };

                resultItems.Add(resultItem);

                result.Details.Add(new QuizResultItemDto
                {
                    Question = question.Question,
                    SelectedAnswer = selected,
                    CorrectAnswer = question.CorrectAnswer,
                    IsCorrect = isCorrect
                });
            }

            // Database'e kaydet
            var quizResult = new QuizResult
            {
                UserId = request.UserId,
                QuizId = request.QuizId,
                Score = result.Score,
                TotalQuestions = result.Total,
                Items = resultItems
            };

            quizResult = await _quizRepository.AddResultAsync(quizResult);
            result.QuizResultId = quizResult.Id;

            return result;
        }
    }
}