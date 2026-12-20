using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.ActivateProduct;

public sealed record ActivateProductCommand(
    Guid Id) : ICommand<Guid>;