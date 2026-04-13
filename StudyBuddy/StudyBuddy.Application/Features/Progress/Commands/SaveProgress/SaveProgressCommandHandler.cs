using MediatR;
using StudyBuddy.Application.Interfaces;
using ProgressEntity = StudyBuddy.Domain.Entities.Progress;

namespace StudyBuddy.Application.Features.Progress.Commands.SaveProgress
{
    public class SaveProgressCommandHandler : IRequestHandler<SaveProgressCommand, int>
    {
        private readonly IProgressRepository _progressRepository;

        public SaveProgressCommandHandler(IProgressRepository progressRepository)
        {
            _progressRepository = progressRepository;
        }

        public async Task<int> Handle(SaveProgressCommand request, CancellationToken cancellationToken)
        {
            var progress = new ProgressEntity
            {
                UserId = request.UserId,
                Topic = request.Topic,
                Score = request.Score,
                TotalQuestions = request.TotalQuestions,
                Level = request.Level
            };

            var saved = await _progressRepository.AddAsync(progress);
            return saved.Id;
        }
    }
}