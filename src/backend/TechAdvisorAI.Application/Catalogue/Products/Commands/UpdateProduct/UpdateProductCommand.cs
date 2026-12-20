using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Slug,
    string Brand,
    string? Description) : ICommand<Guid>;