using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Infrastructure.AI.Services;

namespace TechAdvisorAI.UnitTests.Infrastructure.AI;

public sealed class DisabledAiAssistantServiceTests
{
    [Fact]
    public async Task AskAsync_AiDisabled_ThrowsUnavailableException()
    {
        var service = new DisabledAiAssistantService();

        await Assert.ThrowsAsync<AiServiceUnavailableException>(
            () => service.AskAsync("Explain NVMe."));
    }

    [Fact]
    public async Task AskAsync_CallerCancelled_PropagatesCancellation()
    {
        var service = new DisabledAiAssistantService();

        using var cancellation = new CancellationTokenSource();

        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.AskAsync(
                "Explain NVMe.",
                cancellation.Token));
    }
}