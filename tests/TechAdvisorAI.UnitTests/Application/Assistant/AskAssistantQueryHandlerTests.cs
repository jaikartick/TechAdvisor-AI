using NSubstitute;
using TechAdvisorAI.Application.Assistant.Services;
using TechAdvisorAI.Application.Assistant.Queries.AskAssistant;

namespace TechAdvisorAI.UnitTests.Application.Assistant;

public sealed class AskAssistantQueryHandlerTests
{
    private readonly IAiAssistantService _aiService =
        Substitute.For<IAiAssistantService>();

    [Fact]
    public async Task HandleAsync_ValidQuestion_ReturnsAnswer()
    {
        // Arrange
        var query = new AskAssistantQuery("Explain NVMe SSDs.");
        const string answer = "NVMe is a storage protocol.";

        using var cts = new CancellationTokenSource();

        _aiService.AskAsync(query.Question, cts.Token)
            .Returns(answer);

        var handler = new AskAssistantQueryHandler(_aiService);

        // Act
        var result = await handler.HandleAsync(query, cts.Token);

        // Assert
        Assert.Equal(answer, result.Answer);

        await _aiService.Received(1)
            .AskAsync(query.Question, cts.Token);
    }

    [Fact]
    public async Task HandleAsync_ServiceFails_PropagatesException()
    {
        // Arrange
        var query = new AskAssistantQuery("Explain SSDs.");

        var exception = new InvalidOperationException(
            "AI service unavailable.");

        _aiService.AskAsync(
                query.Question,
                Arg.Any<CancellationToken>())
            .Returns(Task.FromException<string>(exception));

        var handler = new AskAssistantQueryHandler(_aiService);

        // Act
        var result = await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(query));

        // Assert
        Assert.Same(exception, result);
    }
}