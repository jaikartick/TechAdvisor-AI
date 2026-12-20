using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Infrastructure.Persistence;

namespace TechAdvisorAI.Infrastructure.Catalogue.Repositories;

public sealed class CategoryRepository(
    TechAdvisorDbContext dbContext)
    : ICategoryRepository
{
    public Task<Category?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Categories
            .AsTracking()
            .SingleOrDefaultAsync(
                category => category.Id == id,
                cancellationToken);
    }

    public Task<bool> ExistsByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Categories
            .AnyAsync(
                category => category.Id == id,
                cancellationToken);
    }

    public Task<bool> ExistsBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Categories
            .AnyAsync(
                category => category.Slug == slug,
                cancellationToken);
    }

    public void Add(Category category)
    {
        dbContext.Categories.Add(category);
    }
}