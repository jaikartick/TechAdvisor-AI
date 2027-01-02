using System.Text.Json.Serialization;

namespace TechAdvisorAI.Infrastructure.AI.Models;

internal sealed record OllamaChatRequest(
    [property: JsonPropertyName("model")]
    string Model,

    [property: JsonPropertyName("messages")]
    IReadOnlyList<OllamaChatMessage> Messages,

    [property: JsonPropertyName("stream")]
    bool Stream,

    [property: JsonPropertyName("think")]
    bool Think,

    [property: JsonPropertyName("options")]
    OllamaGenerationOptions Options);

internal sealed record OllamaChatMessage(
    [property: JsonPropertyName("role")]
    string Role,

    [property: JsonPropertyName("content")]
    string Content);

internal sealed record OllamaGenerationOptions(
    [property: JsonPropertyName("temperature")]
    double Temperature,

    [property: JsonPropertyName("num_ctx")]
    int ContextWindow,

    [property: JsonPropertyName("num_predict")]
    int MaxOutputTokens);