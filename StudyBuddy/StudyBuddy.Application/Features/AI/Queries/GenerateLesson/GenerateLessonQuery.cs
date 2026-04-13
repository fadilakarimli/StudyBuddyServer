
using MediatR;

namespace StudyBuddy.Application.Features.AI.Queries.GenerateLesson
{
    public class GenerateLessonQuery : IRequest<string>
    {
        public string Topic { get; set; }
        public string Level { get; set; }
    }
}
