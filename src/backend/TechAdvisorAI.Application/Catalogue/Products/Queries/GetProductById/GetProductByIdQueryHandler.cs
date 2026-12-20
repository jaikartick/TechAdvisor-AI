using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(
    IProductReadService productReadService)
    : IQueryHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> HandleAsync(
        GetProductByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.Id == Guid.Empty)
        {
            throw new ValidationException(
                "Product ID cannot be empty.");
        }

        var product = await productReadService.GetByIdAsync(
            query.Id,
            cancellationToken);

        if (product is null ||
            (!query.IncludeInactive && !product.IsActive))
        {
            throw new NotFoundException(
                "Product", query.Id);
        }

        return product;
    }
}