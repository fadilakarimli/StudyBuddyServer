using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.AI.Queries.GenerateChat
{
    public class GenerateChatQuery : IRequest<string>
    {
        public string Message { get; set; } = string.Empty;
    }
}
