using System.ComponentModel.DataAnnotations;

namespace TechAdvisorAI.Api.Contracts.Catalogue;

public sealed record UpdateProductRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MaxLength(220)]
    public string Slug { get; init; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Brand { get; init; } = string.Empty;

    public string? Description { get; init; }
}