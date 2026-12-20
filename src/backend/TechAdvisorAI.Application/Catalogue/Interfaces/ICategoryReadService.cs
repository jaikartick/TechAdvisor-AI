using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Application.Catalogue.Interfaces;

public interface ICategoryReadService
{
    Task<CategoryDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResult<CategoryDto>> GetCategoriesAsync(
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);
}