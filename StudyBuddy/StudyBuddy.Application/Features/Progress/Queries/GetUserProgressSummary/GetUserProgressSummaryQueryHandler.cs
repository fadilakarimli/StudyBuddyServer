using MediatR;

namespace StudyBuddy.Application.Features.Progress.Queries.GetUserProgressSummary
{
    public class GetUserProgressSummaryQuery : IRequest<UserProgressSummaryDto>
    {
        public int UserId { get; set; }
    }

    public class UserProgressSummaryDto
    {
        public int TotalQuizzes { get; set; }
        public double AveragePercent { get; set; }
        public string? WeakestTopic { get; set; }
        public string? StrongestTopic { get; set; }
    }
}