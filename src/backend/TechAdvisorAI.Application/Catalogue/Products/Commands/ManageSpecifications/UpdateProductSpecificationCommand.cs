using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProductSpecification;

public sealed record UpdateProductSpecificationCommand(
    Guid Id,
    string Name,
    string Value) : ICommand<Guid>;