namespace TechAdvisorAI.Application.Catalogue.Products.DTOs;

public sealed record ProductSummaryDto(
    Guid Id,
    string Name,
    string Slug,
    string Brand,
    string Sku,
    Guid CategoryId,
    decimal Amount,
    string Currency,
    bool IsActive);