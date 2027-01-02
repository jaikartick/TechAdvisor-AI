using System.ComponentModel.DataAnnotations;
namespace TechAdvisorAI.Infrastructure.AI.Configuration;

public sealed class OllamaOptions
{
    public const string SectionName = "AI:Ollama";

    [Required]
    public string BaseUrl { get; init; } =
        "http://localhost:11434";

    [Required]
    public string Model { get; init; } = "qwen3:4b";

    [Range(0.0, 2.0)]
    public double Temperature { get; init; } = 0.2;

    [Range(1, int.MaxValue)]
    public int ContextWindow { get; init; } = 4096;

    [Range(1, int.MaxValue)]
    public int MaxOutputTokens { get; init; } = 2048;

    [Range(1, 600)]
    public int TimeoutSeconds { get; init; } = 90;

    public bool Think { get; init; } = true;
}