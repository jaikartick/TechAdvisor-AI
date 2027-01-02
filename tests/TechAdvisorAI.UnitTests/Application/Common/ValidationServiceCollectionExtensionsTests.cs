
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TechAdvisorAI.Application.Assistant.Queries.AskAssistant;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Validation;

using ApplicationValidationException =
    TechAdvisorAI.Application.Common.Exceptions.ValidationException;

namespace TechAdvisorAI.UnitTests.Application.Common.Validation;

public sealed class ValidationServiceCollectionExtensionsTests
{
    [Fact]
    public void ResolveHandler_RegisteredHandler_ReturnsDecorator()
    {
        // Arrange
        using var provider = CreateServiceProvider();
        using var scope = provider.CreateScope();

        // Act
        var handler = ResolveHandler(scope);

        // Assert
        Assert.IsType<
            ValidationQueryHandlerDecorator<
                AskAssistantQuery,
                AskAssistantResponse>>(handler);
    }

    [Fact]
    public void ResolveValidators_RegisteredValidator_ReturnsValidator()
    {
        // Arrange
        using var provider = CreateServiceProvider();
        using var scope = provider.CreateScope();

        // Act
        var validators = scope.ServiceProvider
            .GetServices<IValidator<AskAssistantQuery>>();

        // Assert
        var validator = Assert.Single(validators);

        Assert.IsType<AskAssistantQueryValidator>(validator);
    }

    [Fact]
    public async Task HandleAsync_ValidQuery_InvokesRegisteredHandler()
    {
        // Arrange
        using var provider = CreateServiceProvider();
        using var scope = provider.CreateScope();

        var handler = ResolveHandler(scope);

        var innerHandler = scope.ServiceProvider
            .GetRequiredService<TestQueryHandler>();

        var query = new AskAssistantQuery("Explain SSDs.");

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        Assert.Equal("Test answer", result.Answer);
        Assert.Equal(1, innerHandler.InvocationCount);
    }

    [Fact]
    public async Task HandleAsync_InvalidQuery_BlocksRegisteredHandler()
    {
        // Arrange
        using var provider = CreateServiceProvider();
        using var scope = provider.CreateScope();

        var handler = ResolveHandler(scope);

        var innerHandler = scope.ServiceProvider
            .GetRequiredService<TestQueryHandler>();

        // Act
        var exception =
            await Assert.ThrowsAsync<ApplicationValidationException>(
                () => handler.HandleAsync(
                    new AskAssistantQuery("")));

        // Assert
        Assert.Equal("Question is required.", exception.Message);
        Assert.Equal(0, innerHandler.InvocationCount);
    }

    [Fact]
    public void ResolveHandler_SameScope_ReturnsSameInstance()
    {
        // Arrange
        using var provider = CreateServiceProvider();
        using var scope = provider.CreateScope();

        // Act
        var first = ResolveHandler(scope);
        var second = ResolveHandler(scope);

        // Assert
        Assert.Same(first, second);
    }

    [Fact]
    public void ResolveHandler_DifferentScopes_ReturnsDifferentInstances()
    {
        // Arrange
        using var provider = CreateServiceProvider();

        using var firstScope = provider.CreateScope();
        using var secondScope = provider.CreateScope();

        // Act
        var first = ResolveHandler(firstScope);
        var second = ResolveHandler(secondScope);

        // Assert
        Assert.NotSame(first, second);
    }

    [Fact]
    public void ResolveInnerHandler_SameScope_ReturnsSameInstance()
    {
        // Arrange
        using var provider = CreateServiceProvider();
        using var scope = provider.CreateScope();

        // Act
        var first = scope.ServiceProvider
            .GetRequiredService<TestQueryHandler>();

        var second = scope.ServiceProvider
            .GetRequiredService<TestQueryHandler>();

        // Assert
        Assert.Same(first, second);
    }

    [Fact]
    public void ResolveInnerHandler_DifferentScopes_ReturnsDifferentInstances()
    {
        // Arrange
        using var provider = CreateServiceProvider();

        using var firstScope = provider.CreateScope();
        using var secondScope = provider.CreateScope();

        // Act
        var first = firstScope.ServiceProvider
            .GetRequiredService<TestQueryHandler>();

        var second = secondScope.ServiceProvider
            .GetRequiredService<TestQueryHandler>();

        // Assert
        Assert.NotSame(first, second);
    }

    private static IQueryHandler<
        AskAssistantQuery,
        AskAssistantResponse> ResolveHandler(IServiceScope scope)
    {
        return scope.ServiceProvider
            .GetRequiredService<
                IQueryHandler<
                    AskAssistantQuery,
                    AskAssistantResponse>>();
    }

    private static ServiceProvider CreateServiceProvider()
    {
        var services = new ServiceCollection();

        services.AddScoped<
            IValidator<AskAssistantQuery>,
            AskAssistantQueryValidator>();

        services.AddValidatedQueryHandler<
            AskAssistantQuery,
            AskAssistantResponse,
            TestQueryHandler>();

        return services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });
    }

    public sealed class TestQueryHandler
        : IQueryHandler<
            AskAssistantQuery,
            AskAssistantResponse>
    {
        public int InvocationCount { get; private set; }

        public Task<AskAssistantResponse> HandleAsync(
            AskAssistantQuery query,
            CancellationToken cancellationToken = default)
        {
            InvocationCount++;

            return Task.FromResult(
                new AskAssistantResponse("Test answer"));
        }
    }
}
