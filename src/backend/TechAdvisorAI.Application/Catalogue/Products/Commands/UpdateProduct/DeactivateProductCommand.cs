using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.DeactivateProduct;

public sealed record DeactivateProductCommand(
    Guid Id) : ICommand<Guid>;