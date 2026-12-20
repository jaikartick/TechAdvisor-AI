using System.ComponentModel.DataAnnotations;

namespace TechAdvisorAI.Api.Contracts.Catalogue;

public sealed record CreateCategoryRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Slug { get; init; } = string.Empty;

    public string? Description { get; init; }
}