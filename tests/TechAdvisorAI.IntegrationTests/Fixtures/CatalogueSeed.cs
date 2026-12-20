using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;

namespace TechAdvisorAI.IntegrationTests.Fixtures;

// Only this adapter depends on Catalogue's existing constructor and behavior names.
public static class CatalogueSeed
{
    public static async Task<Guid> SeedProductAsync(PostgreSqlFixture fixture, decimal amount = 100m)
    {
        await using var db = fixture.CreateDbContext();
        var suffix = Guid.NewGuid().ToString("N")[..12];
        var now = DateTimeOffset.UtcNow;
        var category = new Category("Electronics", "electronics-" + suffix, null);
        var product = new Product("Laptop", "laptop-" + suffix, "Test", new Sku("LAP-" + suffix),
            category.Id, new Money(amount, "INR"), null, now);
        product.Activate(now);
        db.Set<Category>().Add(category);
        db.Set<Product>().Add(product);
        await db.SaveChangesAsync();
        return product.Id;
    }
    public static async Task ChangePriceAsync(PostgreSqlFixture fixture, Guid productId, decimal amount)
    {
        await using var db = fixture.CreateDbContext();
        var product = await db.Set<Product>().FindAsync(productId) ?? throw new InvalidOperationException();
        product.ChangePrice(new Money(amount, "INR"), DateTimeOffset.UtcNow);
        await db.SaveChangesAsync();
    }
}
