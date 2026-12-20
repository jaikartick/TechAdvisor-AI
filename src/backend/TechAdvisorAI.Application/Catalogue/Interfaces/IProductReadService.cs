using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Catalogue.Products.Models;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.Application.Catalogue.Interfaces;

public interface IProductReadService
{
    Task<ProductDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ProductSummaryDto>> SearchAsync(
        ProductSearchFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default);
}