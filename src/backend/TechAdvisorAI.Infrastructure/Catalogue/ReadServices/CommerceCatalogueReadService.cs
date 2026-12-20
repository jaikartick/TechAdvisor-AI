using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Infrastructure.Persistence;

namespace TechAdvisorAI.Infrastructure.Catalogue.ReadServices;

public sealed class CommerceCatalogueReadService(
    TechAdvisorDbContext dbContext)
    : ICommerceCatalogueReadService
{
    public async Task<IReadOnlyDictionary<Guid, CommerceProductDto>> GetByIdsAsync(IEnumerable<Guid> productIds, CancellationToken cancellationToken = default)
    {
        var ids = productIds.Distinct().ToArray();

        return await dbContext.Products
            .AsNoTracking()
            .Where(product => ids.Contains(product.Id))
            .Select(product => new CommerceProductDto(
                product.Id,
                product.Sku.Value,
                product.Name,
                product.Price.Amount,
                product.Price.Currency,
                product.IsActive))
            .ToDictionaryAsync(
                product => product.Id,
                cancellationToken);
    }
}