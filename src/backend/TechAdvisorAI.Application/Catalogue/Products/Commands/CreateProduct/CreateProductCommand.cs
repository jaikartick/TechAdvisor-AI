using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Slug,
    string Brand,
    string Sku,
    Guid CategoryId,
    decimal Amount,
    string Currency,
    string? Description) : ICommand<Guid>;