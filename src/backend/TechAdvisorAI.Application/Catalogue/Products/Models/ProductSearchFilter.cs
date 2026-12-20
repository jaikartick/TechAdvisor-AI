using TechAdvisorAI.Application.Common.Exceptions;

namespace TechAdvisorAI.Application.Catalogue.Products.Models;

public sealed record ProductSearchFilter
{
    public string? SearchTerm { get; }
    public Guid? CategoryId { get; }
    public string? Brand { get; }
    public decimal? MinPrice { get; }
    public decimal? MaxPrice { get; }
    public string? Currency { get; }
    public bool? IsActive { get; }
    public ProductSortBy SortBy { get; }
    public bool SortDescending { get; }

    public ProductSearchFilter(
        string? searchTerm = null,
        Guid? categoryId = null,
        string? brand = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        string? currency = null,
        bool? isActive = true,
        ProductSortBy sortBy = ProductSortBy.Name,
        bool sortDescending = false)
    {
        if (categoryId == Guid.Empty)
        {
            throw new ValidationException(
                "Category ID cannot be empty.");
        }

        if (minPrice is < 0 || maxPrice is < 0)
        {
            throw new ValidationException(
                "Price filters cannot be negative.");
        }

        if (minPrice.HasValue &&
            maxPrice.HasValue &&
            minPrice.Value > maxPrice.Value)
        {
            throw new ValidationException(
                "Minimum price cannot exceed maximum price.");
        }

        if (!Enum.IsDefined(sortBy))
        {
            throw new ValidationException(
                "Invalid product sorting option.");
        }

        var normalizedCurrency =
            NormalizeOptionalString(currency)?.ToUpperInvariant();

        if (normalizedCurrency is not null &&
            (normalizedCurrency.Length != 3 ||
             !normalizedCurrency.All(char.IsAsciiLetter)))
        {
            throw new ValidationException(
                "Currency must contain exactly three ASCII letters.");
        }

        if ((minPrice.HasValue ||
             maxPrice.HasValue ||
             sortBy == ProductSortBy.Price) &&
            normalizedCurrency is null)
        {
            throw new ValidationException(
                "Currency is required for price filtering or sorting.");
        }

        SearchTerm = NormalizeOptionalString(searchTerm);
        CategoryId = categoryId;
        Brand = NormalizeOptionalString(brand);
        MinPrice = minPrice;
        MaxPrice = maxPrice;
        Currency = normalizedCurrency;
        IsActive = isActive;
        SortBy = sortBy;
        SortDescending = sortDescending;
    }

    private static string? NormalizeOptionalString(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}