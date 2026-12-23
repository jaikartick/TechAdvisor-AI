using Microsoft.Extensions.Logging;
using TechAdvisorAI.Seeder.Data;
using TechAdvisorAI.Seeder.Seeders;

namespace TechAdvisorAI.Seeder;

internal sealed class DatabaseSeeder(
    CategorySeeder categories,
    ProductSeeder products,
    InventorySeeder inventory,
    CustomerSeeder customers,
    ILogger<DatabaseSeeder> logger)
{
    public async Task RunAsync(CancellationToken ct)
    {
        logger.LogInformation("Starting development seed: {Categories} categories, {Products} products, {Customers} customers.",
            SeedData.Categories.Count, SeedData.Products.Count, SeedData.Customers.Count);

        var categoryIds = await categories.SeedAsync(SeedData.Categories, ct);
        var productIds = await products.SeedAsync(SeedData.Products, categoryIds, ct);
        await inventory.SeedAsync(SeedData.Inventory, productIds, ct);
        await customers.SeedAsync(SeedData.Customers, ct);

        logger.LogInformation("Development seed completed. Existing records were preserved.");
    }
}
