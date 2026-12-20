using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Application.Catalogue.Products.Queries.SearchProducts;

public sealed class SearchProductsQueryHandler(
    IProductReadService productReadService)
    : IQueryHandler<SearchProductsQuery, PagedResult<ProductSummaryDto>>
{
    public Task<PagedResult<ProductSummaryDto>> HandleAsync(
        SearchProductsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.Filter is null)
        {
            throw new ValidationException(
                "Product search filter is required.");
        }

        if (query.Pagination is null)
        {
            throw new ValidationException(
                "Pagination details are required.");
        }

        return productReadService.SearchAsync(
            query.Filter,
            query.Pagination,
            cancellationToken);
    }
}