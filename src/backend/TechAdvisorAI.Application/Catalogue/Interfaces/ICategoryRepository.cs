using TechAdvisorAI.Domain.Catalogue.Entities;

namespace TechAdvisorAI.Application.Catalogue.Interfaces;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    void Add(Category category);
}