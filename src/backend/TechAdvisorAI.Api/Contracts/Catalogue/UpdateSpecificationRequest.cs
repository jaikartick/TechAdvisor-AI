using System.ComponentModel.DataAnnotations;

namespace TechAdvisorAI.Api.Contracts.Catalogue;

public sealed record UpdateSpecificationRequest
{
    [Required]
    [MaxLength(500)]
    public string Value { get; init; } = string.Empty;
}