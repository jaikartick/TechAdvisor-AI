using System.ComponentModel.DataAnnotations;
using TechAdvisorAI.Application.Catalogue.Products.Models;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Api.Contracts.Catalogue;

public sealed record SearchProductsRequest
{
    public string? SearchTerm { get; init; }

    public Guid? CategoryId { get; init; }

    public string? Brand { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? MinPrice { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? MaxPrice { get; init; }

    [StringLength(3, MinimumLength = 3)]
    public string? Currency { get; init; }

    public ProductSortBy SortBy { get; init; } =
        ProductSortBy.Name;

    public bool SortDescending { get; init; }

    public bool IncludeInactive { get; init; }

    [Range(1, int.MaxValue)]
    public int PageNumber { get; init; } =
        PaginationRequest.DefaultPageNumber;

    [Range(1, 100)]
    public int PageSize { get; init; } =
        PaginationRequest.DefaultPageSize;
}