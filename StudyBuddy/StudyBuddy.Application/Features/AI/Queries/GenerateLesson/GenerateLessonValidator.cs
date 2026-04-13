using FluentValidation;

namespace StudyBuddy.Application.Features.AI.Queries.GenerateLesson
{
    public class GenerateLessonValidator : AbstractValidator<GenerateLessonQuery>
    {
        public GenerateLessonValidator()
        {
            RuleFor(x => x.Topic)
                .NotEmpty().WithMessage("Topic boş ola bilməz");

            RuleFor(x => x.Level)
                .NotEmpty().WithMessage("Level boş ola bilməz");
        }
    }
}
