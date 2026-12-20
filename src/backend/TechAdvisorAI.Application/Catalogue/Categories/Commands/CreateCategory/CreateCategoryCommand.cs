using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Categories.Commands.CreateCategory;

public sealed record CreateCategoryCommand(
    string Name,
    string Slug,
    string? Description) : ICommand<Guid>;