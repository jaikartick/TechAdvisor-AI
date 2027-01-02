using TechAdvisorAI.Application.Assistant.Services;
using TechAdvisorAI.Application.Common.Exceptions;

namespace TechAdvisorAI.Infrastructure.AI.Services;

public sealed class DisabledAiAssistantService
    : IAiAssistantService
{
    public Task<string> AskAsync(
        string question,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        throw new AiServiceUnavailableException(
            "The AI assistant is currently disabled.");
    }
}