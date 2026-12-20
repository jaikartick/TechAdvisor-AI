using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Infrastructure.Persistence;

namespace TechAdvisorAI.Infrastructure.Catalogue.Repositories;

public sealed class ProductRepository(
    TechAdvisorDbContext dbContext)
    : IProductRepository
{
    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return dbContext.Products
            .AsTracking()
            .Include(product => product.Specifications)
            .SingleOrDefaultAsync(
                product => product.Id == id,
                cancellationToken);
    }

    public Task<bool> ExistsBySkuAsync(Sku sku, CancellationToken cancellationToken = default)
    {
        return dbContext.Products
            .AnyAsync(
                product => product.Sku == sku,
                cancellationToken);
    }

    public Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return dbContext.Products
            .AnyAsync(
                product => product.Slug == slug,
                cancellationToken);
    }

    public void Add(Product product)
    {
        dbContext.Products.Add(product);
    }
}