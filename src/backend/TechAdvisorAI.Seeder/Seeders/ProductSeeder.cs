using Microsoft.Extensions.Logging;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Catalogue.Products.Models;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Seeder.Models;

namespace TechAdvisorAI.Seeder.Seeders;

internal sealed class ProductSeeder(
    IProductReadService readService,
    IProductRepository repository,
    ICategoryRepository categories,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<ProductSeeder> logger)
{
    public async Task<IReadOnlyDictionary<string, Guid>> SeedAsync(
        IReadOnlyList<ProductSeedModel> seeds,
        IReadOnlyDictionary<string, Guid> categoryIds,
        CancellationToken ct)
    {
        var ids = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        var existing = new Dictionary<string, ProductSummaryDto>(StringComparer.OrdinalIgnoreCase);

        // Include inactive products so a manually deactivated product is not recreated.
        var filter = new ProductSearchFilter(isActive: null);
        for (var page = 1; ; page++)
        {
            var result = await readService.SearchAsync(filter,
                new PaginationRequest(page, PaginationRequest.MaximumPageSize), ct);

            foreach (var product in result.Items)
                existing.Add(product.Sku, product);

            if (!result.HasNextPage)
                break;
        }

        var inserted = 0;
        foreach (var seed in seeds)
        {
            ct.ThrowIfCancellationRequested();

            var categoryId = categoryIds[seed.CategorySlug];
            var sku = new Sku(seed.Sku);

            if (existing.TryGetValue(sku.Value, out var found))
            {
                // An SKU represents a stable seed identity. Do not modify an existing product.
                if (!string.Equals(found.Slug, seed.Slug, StringComparison.OrdinalIgnoreCase) ||
                    found.CategoryId != categoryId)
                    throw new InvalidOperationException($"Seed SKU '{sku.Value}' belongs to a different slug or category. Review the existing product.");

                ids.Add(sku.Value, found.Id);
                continue;
            }

            if (!await categories.ExistsByIdAsync(categoryId, ct))
                throw new InvalidOperationException($"Missing category: {seed.CategorySlug}.");

            if (await repository.ExistsBySkuAsync(sku, ct) ||
                await repository.ExistsBySlugAsync(seed.Slug, ct))
                throw new InvalidOperationException($"Product SKU or slug already exists without a matching read result: {sku.Value}.");

            // The existing CreateProduct, AddSpecification and Activate handlers each save.
            // Use their underlying domain aggregate and repository to save the entire new
            // product in one atomic unit of work instead of leaving a partial product.
            var now = timeProvider.GetUtcNow();
            var product = new Product(seed.Name, seed.Slug, seed.Brand, sku, categoryId,
                new Money(seed.Amount, "INR"), seed.Description, now);

            foreach (var (name, value) in seed.Specifications)
                product.AddSpecification(new Specification(name, value), now);

            product.Activate(now);
            repository.Add(product);
            await unitOfWork.SaveChangesAsync(ct);

            ids.Add(sku.Value, product.Id);
            inserted++;
            logger.LogInformation("Created product {Sku}", sku.Value);
        }

        logger.LogInformation("Products: {Inserted} inserted, {Skipped} skipped.", inserted, seeds.Count - inserted);
        return ids;
    }
}
