using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategories;

public sealed record GetCategoriesQuery(
    PaginationRequest Pagination)
    : IQuery<PagedResult<CategoryDto>>;