using MediatR;
using StudyBuddy.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.AI.Queries.GenerateChat
{
    public class GenerateChatQueryHandler : IRequestHandler<GenerateChatQuery, string>
    {
        private readonly IAIService _aiService;

        public GenerateChatQueryHandler(IAIService aiService)
        {
            _aiService = aiService;
        }

        public async Task<string> Handle(GenerateChatQuery request, CancellationToken cancellationToken)
        {
            return await _aiService.GenerateChatResponse(request.Message);
        }
    }
}
