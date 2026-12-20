using System.ComponentModel.DataAnnotations;

namespace TechAdvisorAI.Api.Contracts.Catalogue;

public sealed record ChangeProductPriceRequest
{
    [Required]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? Amount { get; init; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; init; } = string.Empty;
}