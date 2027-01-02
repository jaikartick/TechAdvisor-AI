using TechAdvisorAI.Application.Common.Interfaces;
namespace TechAdvisorAI.Application.Assistant.Queries.AskAssistant;

public sealed record AskAssistantQuery(string Question) :IQuery<AskAssistantResponse>;