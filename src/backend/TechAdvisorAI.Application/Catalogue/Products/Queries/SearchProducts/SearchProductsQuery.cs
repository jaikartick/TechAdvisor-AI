using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Catalogue.Products.Models;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Application.Catalogue.Products.Queries.SearchProducts;

public sealed record SearchProductsQuery(
    ProductSearchFilter Filter,
    PaginationRequest Pagination)
    : IQuery<PagedResult<ProductSummaryDto>>;