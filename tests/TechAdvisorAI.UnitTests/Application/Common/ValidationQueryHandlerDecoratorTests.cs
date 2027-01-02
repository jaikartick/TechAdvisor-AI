
using FluentValidation;
using NSubstitute;
using TechAdvisorAI.Application.Assistant.Queries.AskAssistant;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Validation;

using ApplicationValidationException =
    TechAdvisorAI.Application.Common.Exceptions.ValidationException;

namespace TechAdvisorAI.UnitTests.Application.Common.Validation;

public sealed class ValidationQueryHandlerDecoratorTests
{
    private readonly IQueryHandler<
        AskAssistantQuery,
        AskAssistantResponse> _innerHandler;

    private readonly AskAssistantQueryValidator _validator;

    public ValidationQueryHandlerDecoratorTests()
    {
        _innerHandler = Substitute.For<
            IQueryHandler<
                AskAssistantQuery,
                AskAssistantResponse>>();

        _validator = new AskAssistantQueryValidator();
    }

    [Fact]
    public async Task HandleAsync_ValidQuery_InvokesInnerHandler()
    {
        // Arrange
        var query = new AskAssistantQuery("Explain NVMe SSDs.");

        var expected = new AskAssistantResponse(
            "NVMe is a storage protocol.");

        _innerHandler.HandleAsync(
                query,
                Arg.Any<CancellationToken>())
            .Returns(expected);

        var decorator = CreateDecorator(_validator);

        // Act
        var result = await decorator.HandleAsync(query);

        // Assert
        Assert.Same(expected, result);

        await _innerHandler.Received(1)
            .HandleAsync(
                query,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_InvalidQuery_DoesNotInvokeInnerHandler()
    {
        // Arrange
        var query = new AskAssistantQuery("");

        var decorator = CreateDecorator(_validator);

        // Act
        var exception = await Assert.ThrowsAsync<
            ApplicationValidationException>(
                () => decorator.HandleAsync(query));

        // Assert
        Assert.Equal(
            "Question is required.",
            exception.Message);

        await _innerHandler.DidNotReceive()
            .HandleAsync(
                Arg.Any<AskAssistantQuery>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NoValidators_InvokesInnerHandler()
    {
        // Arrange
        var query = new AskAssistantQuery("");

        var expected = new AskAssistantResponse("Test response");

        _innerHandler.HandleAsync(
                query,
                Arg.Any<CancellationToken>())
            .Returns(expected);

        var decorator = CreateDecorator();

        // Act
        var result = await decorator.HandleAsync(query);

        // Assert
        Assert.Same(expected, result);

        await _innerHandler.Received(1)
            .HandleAsync(
                query,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_MultipleValidators_AggregatesFailures()
    {
        // Arrange
        var query = new AskAssistantQuery("");

        var additionalValidator =
            new InlineValidator<AskAssistantQuery>();

        additionalValidator.RuleFor(x => x.Question)
            .MinimumLength(5)
            .WithMessage("Question is too short.");

        var decorator = CreateDecorator(
            _validator,
            additionalValidator);

        // Act
        var exception = await Assert.ThrowsAsync<
            ApplicationValidationException>(
                () => decorator.HandleAsync(query));

        // Assert
        Assert.Contains(
            "Question is required.",
            exception.Message);

        Assert.Contains(
            "Question is too short.",
            exception.Message);

        await _innerHandler.DidNotReceive()
            .HandleAsync(
                Arg.Any<AskAssistantQuery>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_DuplicateFailures_ReturnsUniqueMessages()
    {
        // Arrange
        var query = new AskAssistantQuery("");

        var decorator = CreateDecorator(
            _validator,
            new AskAssistantQueryValidator());

        // Act
        var exception = await Assert.ThrowsAsync<
            ApplicationValidationException>(
                () => decorator.HandleAsync(query));

        // Assert
        Assert.Equal(
            "Question is required.",
            exception.Message);

        await _innerHandler.DidNotReceive()
            .HandleAsync(
                Arg.Any<AskAssistantQuery>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ValidQuery_PropagatesCancellationToken()
    {
        // Arrange
        using var cancellationSource =
            new CancellationTokenSource();

        var token = cancellationSource.Token;

        var query = new AskAssistantQuery("Explain SSDs.");

        _innerHandler.HandleAsync(query, token)
            .Returns(new AskAssistantResponse("Test response"));

        var decorator = CreateDecorator(_validator);

        // Act
        await decorator.HandleAsync(query, token);

        // Assert
        await _innerHandler.Received(1)
            .HandleAsync(query, token);
    }

    [Fact]
    public async Task HandleAsync_CancelledRequest_DoesNotInvokeInnerHandler()
    {
        // Arrange
        using var cancellationSource =
            new CancellationTokenSource();

        cancellationSource.Cancel();

        var query = new AskAssistantQuery("Explain SSDs.");

        var decorator = CreateDecorator(_validator);

        // Act
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => decorator.HandleAsync(
                query,
                cancellationSource.Token));

        // Assert
        await _innerHandler.DidNotReceive()
            .HandleAsync(
                Arg.Any<AskAssistantQuery>(),
                Arg.Any<CancellationToken>());
    }

    private ValidationQueryHandlerDecorator<
        AskAssistantQuery,
        AskAssistantResponse> CreateDecorator(
            params IValidator<AskAssistantQuery>[] validators)
    {
        return new ValidationQueryHandlerDecorator<
            AskAssistantQuery,
            AskAssistantResponse>(
                _innerHandler,
                validators);
    }
}
