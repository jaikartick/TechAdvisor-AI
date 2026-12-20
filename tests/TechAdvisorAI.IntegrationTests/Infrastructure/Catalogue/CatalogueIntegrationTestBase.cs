using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Infrastructure.Persistence;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Infrastructure.Catalogue;

public abstract class CatalogueIntegrationTestBase
    : IAsyncLifetime
{
    protected PostgreSqlFixture Fixture { get; }

    protected static readonly DateTimeOffset TestTimestamp =
        new(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);

    protected CatalogueIntegrationTestBase(
        PostgreSqlFixture fixture)
    {
        Fixture = fixture;
    }

    public Task InitializeAsync()
    {
        return Fixture.ResetDatabaseAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    protected TechAdvisorDbContext CreateDbContext()
    {
        return Fixture.CreateDbContext();
    }

    protected async Task<Category> SeedCategoryAsync(
        string name = "Smartphones",
        string slug = "smartphones")
    {
        await using var context = CreateDbContext();

        var category = new Category(
            name,
            slug,
            "Test category");

        context.Categories.Add(category);

        await context.SaveChangesAsync();

        return category;
    }

    protected async Task<Product> SeedProductAsync(
        Guid categoryId,
        string name = "Samsung Galaxy S25",
        string slug = "samsung-galaxy-s25",
        string sku = "SAM-S25-256",
        string brand = "Samsung",
        decimal amount = 79999m,
        string currency = "INR",
        bool isActive = true,
        bool includeSpecifications = false)
    {
        await using var context = CreateDbContext();

        var product = new Product(
            name,
            slug,
            brand,
            new Sku(sku),
            categoryId,
            new Money(amount, currency),
            "Test product",
            TestTimestamp);

        if (includeSpecifications)
        {
            product.AddSpecification(
                new Specification("RAM", "12 GB"),
                TestTimestamp);

            product.AddSpecification(
                new Specification("Storage", "256 GB"),
                TestTimestamp);
        }

        if (isActive)
        {
            product.Activate(TestTimestamp);
        }

        context.Products.Add(product);

        await context.SaveChangesAsync();

        return product;
    }
}