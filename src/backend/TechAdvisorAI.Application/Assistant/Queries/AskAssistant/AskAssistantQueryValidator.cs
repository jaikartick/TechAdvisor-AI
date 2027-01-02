using FluentValidation;

namespace TechAdvisorAI.Application.Assistant.Queries.AskAssistant;

public sealed class AskAssistantQueryValidator
    : AbstractValidator<AskAssistantQuery>
{
    public const int MaxQuestionLength = 2000;

    public AskAssistantQueryValidator()
    {
        RuleFor(x => x.Question)
            .Cascade(CascadeMode.StopOnFirstFailure)
            .NotEmpty()
            .WithMessage("Question is required.")
            .MaximumLength(MaxQuestionLength)
            .WithMessage(
                $"Question must not exceed {MaxQuestionLength} characters.");
    }
}