using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.RemoveProductSpecification;

public sealed record RemoveProductSpecificationCommand(
    Guid Id,
    string Name) : ICommand<Guid>;