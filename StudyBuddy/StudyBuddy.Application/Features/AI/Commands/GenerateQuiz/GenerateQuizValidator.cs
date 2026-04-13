using FluentValidation;

namespace StudyBuddy.Application.Features.AI.Commands.GenerateQuiz
{
    public class GenerateQuizValidator : AbstractValidator<GenerateQuizCommand>
    {
        public GenerateQuizValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId mutleqdir");

            RuleFor(x => x.Topic)
                .NotEmpty().WithMessage("Topic boş ola bilməz");

            RuleFor(x => x.Level)
                .NotEmpty().WithMessage("Level boş ola bilməz");

            RuleFor(x => x.QuestionCount)
                .InclusiveBetween(1, 30)
                .WithMessage("QuestionCount 1-30 aralığında olmalıdır");
        }
    }
}