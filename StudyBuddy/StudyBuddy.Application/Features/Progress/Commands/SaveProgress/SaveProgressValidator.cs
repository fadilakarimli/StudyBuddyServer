using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudyBuddy.Application.Features.Progress.Commands.SaveProgress
{
    public class SaveProgressValidator : AbstractValidator<SaveProgressCommand>
    {
        public SaveProgressValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);
            RuleFor(x => x.Topic).NotEmpty();
            RuleFor(x => x.Level).NotEmpty();
            RuleFor(x => x.TotalQuestions).GreaterThan(0);
            RuleFor(x => x.Score).GreaterThanOrEqualTo(0);
            RuleFor(x => x.Score).LessThanOrEqualTo(x => x.TotalQuestions);
        }
    }
}
