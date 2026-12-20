using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.AddProductSpecification;

public sealed record AddProductSpecificationCommand(
    Guid Id,
    string Name,
    string Value) : ICommand<Guid>;