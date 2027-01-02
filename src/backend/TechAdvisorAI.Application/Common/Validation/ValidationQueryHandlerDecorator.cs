using FluentValidation;
using TechAdvisorAI.Application.Common.Interfaces;

using ApplicationValidationException =
    TechAdvisorAI.Application.Common.Exceptions.ValidationException;

namespace TechAdvisorAI.Application.Common.Validation;

public sealed class ValidationQueryHandlerDecorator<TQuery, TResult>(
    IQueryHandler<TQuery, TResult> innerHandler,
    IEnumerable<IValidator<TQuery>> validators)
    : IQueryHandler<TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    public async Task<TResult> HandleAsync(
        TQuery query,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var context = new ValidationContext<TQuery>(query);

        var errors = new List<string>();

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(
                context,
                cancellationToken);

            errors.AddRange(
                result.Errors.Select(error => error.ErrorMessage));
        }

        if (errors.Count > 0)
        {
            throw new ApplicationValidationException(
                string.Join("; ", errors.Distinct()));
        }

        return await innerHandler.HandleAsync(
            query,
            cancellationToken);
    }
}
