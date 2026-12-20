using System.ComponentModel.DataAnnotations;

namespace TechAdvisorAI.Api.Contracts.Catalogue;

public sealed record CreateProductRequest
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

    [Required]
    [MaxLength(50)]
    public string Sku { get; init; } = string.Empty;

    public Guid CategoryId { get; init; }

    [Required]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? Amount { get; init; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; init; } = string.Empty;

    public string? Description { get; init; }
}