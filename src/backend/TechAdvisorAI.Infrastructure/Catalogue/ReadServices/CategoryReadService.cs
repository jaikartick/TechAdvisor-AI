using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Models;
using TechAdvisorAI.Infrastructure.Persistence;

namespace TechAdvisorAI.Infrastructure.Catalogue.ReadServices;

public sealed class CategoryReadService(
    TechAdvisorDbContext dbContext)
    : ICategoryReadService
{
    public Task<CategoryDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Categories
            .AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new CategoryDto(
                category.Id,
                category.Name,
                category.Slug,
                category.Description))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<CategoryDto>> GetCategoriesAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Categories.AsNoTracking();

        var totalCount = await query.CountAsync(
            cancellationToken);

        var items = await query
            .OrderBy(category => category.Name)
            .ThenBy(category => category.Id)
            .Skip(pagination.Skip)
            .Take(pagination.PageSize)
            .Select(category => new CategoryDto(
                category.Id,
                category.Name,
                category.Slug,
                category.Description))
            .ToListAsync(cancellationToken);

        return new PagedResult<CategoryDto>(
            items,
            totalCount,
            pagination);
    }
}