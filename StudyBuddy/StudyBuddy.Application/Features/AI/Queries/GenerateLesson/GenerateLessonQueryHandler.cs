using MediatR;
using StudyBuddy.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace StudyBuddy.Application.Features.AI.Queries.GenerateLesson
{
    public class GenerateLessonQueryHandler : IRequestHandler<GenerateLessonQuery, string>
    {
        private readonly IAIService _aiService;
        private readonly IMemoryCache _cache;

        public GenerateLessonQueryHandler(IAIService aiService, IMemoryCache cache)
        {
            _aiService = aiService;
            _cache = cache;
        }

        public async Task<string> Handle(GenerateLessonQuery request, CancellationToken cancellationToken)
        {
            var cacheKey = $"lesson-{request.Topic}-{request.Level}";

            if (_cache.TryGetValue(cacheKey, out string cachedLesson))
            {
                return cachedLesson;
            }

            var lesson = await _aiService.GenerateLesson(request.Topic, request.Level);

            _cache.Set(cacheKey, lesson, TimeSpan.FromMinutes(30));

            return lesson;
        }
    }
}
