using Microsoft.Extensions.Logging;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Domain.Inventory.Entities;
using TechAdvisorAI.Seeder.Models;

namespace TechAdvisorAI.Seeder.Seeders;

internal sealed class InventorySeeder(
    IInventoryRepository repository,
    IUnitOfWork unitOfWork,
    ILogger<InventorySeeder> logger)
{
    public async Task SeedAsync(
        IReadOnlyList<InventorySeedModel> seeds,
        IReadOnlyDictionary<string, Guid> productIds,
        CancellationToken ct)
    {
        var inserted = 0;
        foreach (var seed in seeds)
        {
            ct.ThrowIfCancellationRequested();
            var productId = productIds[seed.Sku];

            // Existing stock is operational data. Never replenish or reset it.
            if (await repository.FindAsync(productId, ct) is not null)
                continue;

            // ReceiveStockCommand increments existing stock; that is not appropriate
            // for insert-only seeding. StockItem also supports initial quantity zero.
            repository.Add(new StockItem(productId, seed.Quantity));
            await unitOfWork.SaveChangesAsync(ct);
            inserted++;
            logger.LogInformation("Initialized stock for {Sku}: {Quantity}", seed.Sku, seed.Quantity);
        }

        logger.LogInformation("Inventory: {Inserted} inserted, {Skipped} skipped.", inserted, seeds.Count - inserted);
    }
}
