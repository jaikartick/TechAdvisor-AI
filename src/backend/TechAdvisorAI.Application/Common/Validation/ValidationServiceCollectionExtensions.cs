
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Common.Validation;

public static class ValidationServiceCollectionExtensions
{
    public static IServiceCollection AddValidatedQueryHandler<
        TQuery,
        TResult,
        THandler>(
        this IServiceCollection services)
        where TQuery : IQuery<TResult>
        where THandler : class, IQueryHandler<TQuery, TResult>
    {
        services.AddScoped<THandler>();

        services.AddScoped<IQueryHandler<TQuery, TResult>>(
            serviceProvider =>
            {
                var innerHandler =
                    serviceProvider.GetRequiredService<THandler>();

                var validators =
                    serviceProvider.GetServices<IValidator<TQuery>>();

                return new ValidationQueryHandlerDecorator<
                    TQuery,
                    TResult>(
                    innerHandler,
                    validators);
            });

        return services;
    }
}
