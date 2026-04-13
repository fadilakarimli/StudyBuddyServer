using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.AI.Commands.SubmitQuiz
{
    public class SubmitQuizValidator : AbstractValidator<SubmitQuizCommand>
    {
        public SubmitQuizValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.QuizId).GreaterThan(0);
            RuleFor(x => x.Answers).NotEmpty();
        }
    }
}
