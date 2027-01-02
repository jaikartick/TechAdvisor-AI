namespace TechAdvisorAI.Application.Assistant.Services;

public interface IAiAssistantService
{
    Task<string> AskAsync(
        string question,
        CancellationToken cancellationToken = default);
}