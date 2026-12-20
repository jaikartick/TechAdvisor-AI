using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategories;

public sealed class GetCategoriesQueryHandler(
    ICategoryReadService categoryReadService)
    : IQueryHandler<GetCategoriesQuery, PagedResult<CategoryDto>>
{
    public Task<PagedResult<CategoryDto>> HandleAsync(
        GetCategoriesQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.Pagination is null)
        {
            throw new ValidationException(
                "Pagination details are required.");
        }

        return categoryReadService.GetCategoriesAsync(
            query.Pagination,
            cancellationToken);
    }
}