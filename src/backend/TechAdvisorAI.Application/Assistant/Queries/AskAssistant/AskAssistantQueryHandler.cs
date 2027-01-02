using TechAdvisorAI.Application.Assistant.Services;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Assistant.Queries.AskAssistant;

public sealed class AskAssistantQueryHandler(
    IAiAssistantService aiAssistantService)
    : IQueryHandler<AskAssistantQuery, AskAssistantResponse>
{
    public async Task<AskAssistantResponse> HandleAsync(
        AskAssistantQuery query,
        CancellationToken cancellationToken = default)
    {
        var answer = await aiAssistantService.AskAsync(
            query.Question,
            cancellationToken);

        return new AskAssistantResponse(answer);
    }
}