using MediatR;
using StudyBuddy.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.AI.Commands.SubmitQuiz
{
    public class SubmitQuizCommand : IRequest<QuizResultDto>
    {
        public int UserId { get; set; }
        public int QuizId { get; set; }
        public List<QuizAnswerDto> Answers { get; set; } = new();
    }
}
