using MediatR;
using StudyBuddy.Application.Interfaces;

namespace StudyBuddy.Application.Features.Progress.Queries.GetUserProgress
{
    public class GetUserProgressQueryHandler : IRequestHandler<GetUserProgressQuery, List<UserProgressItemDto>>
    {
        private readonly IProgressRepository _progressRepository;

        public GetUserProgressQueryHandler(IProgressRepository progressRepository)
        {
            _progressRepository = progressRepository;
        }

        public async Task<List<UserProgressItemDto>> Handle(GetUserProgressQuery request, CancellationToken cancellationToken)
        {
            var items = await _progressRepository.GetByUserIdAsync(request.UserId);

            return items.Select(x => new UserProgressItemDto
            {
                Id = x.Id,
                Topic = x.Topic,
                Score = x.Score,
                TotalQuestions = x.TotalQuestions,
                Level = x.Level,
                CreatedDate = x.CreatedDate
            }).ToList();
        }
    }
}