namespace TechAdvisorAI.Application.Catalogue.Products.DTOs;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Slug,
    string Brand,
    string Sku,
    Guid CategoryId,
    decimal Amount,
    string Currency,
    string? Description,
    bool IsActive,
    IReadOnlyList<SpecificationDto> Specifications,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);