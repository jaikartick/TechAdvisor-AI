using System.ComponentModel.DataAnnotations;

namespace TechAdvisorAI.Api.Contracts.Catalogue;

public sealed record AddSpecificationRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Value { get; init; } = string.Empty;
}