using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.ChangeProductPrice;

public sealed record ChangeProductPriceCommand(
    Guid Id,
    decimal Amount,
    string Currency) : ICommand<Guid>;