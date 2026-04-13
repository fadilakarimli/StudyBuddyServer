using MediatR;

namespace StudyBuddy.Application.Features.Progress.Queries.GetUserProgress
{
    public class GetUserProgressQuery : IRequest<List<UserProgressItemDto>>
    {
        public int UserId { get; set; }
    }

    public class UserProgressItemDto
    {
        public int Id { get; set; }
        public string Topic { get; set; } = string.Empty;
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public string Level { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}