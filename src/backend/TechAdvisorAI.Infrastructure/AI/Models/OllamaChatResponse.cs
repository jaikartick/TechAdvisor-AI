using System.Text.Json.Serialization;

namespace TechAdvisorAI.Infrastructure.AI.Models;

internal sealed class OllamaChatResponse
{
    [JsonPropertyName("message")]
    public OllamaResponseMessage? Message { get; init; }

    [JsonPropertyName("done")]
    public bool Done { get; init; }

    [JsonPropertyName("done_reason")]
    public string? DoneReason { get; init; }

    [JsonPropertyName("prompt_eval_count")]
    public int PromptTokenCount { get; init; }

    [JsonPropertyName("eval_count")]
    public int GeneratedTokenCount { get; init; }

    [JsonPropertyName("total_duration")]
    public long TotalDuration { get; init; }
}

internal sealed class OllamaResponseMessage
{
    [JsonPropertyName("content")]
    public string? Content { get; init; }
}