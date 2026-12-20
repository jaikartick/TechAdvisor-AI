using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategoryById;

public sealed class GetCategoryByIdQueryHandler(ICategoryReadService categoryReadService): IQueryHandler<GetCategoryByIdQuery, CategoryDto>
{
    public async Task<CategoryDto> HandleAsync(
        GetCategoryByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.Id == Guid.Empty)
        {
            throw new ValidationException(
                "Category ID cannot be empty.");
        }

        return await categoryReadService.GetByIdAsync(
            query.Id,
            cancellationToken)
            ?? throw new NotFoundException(
                "Category", query.Id);
    }
}