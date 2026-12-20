using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Infrastructure.Catalogue.Repositories;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Infrastructure.Catalogue;

[Collection(PostgreSqlCollection.Name)]
public sealed class CatalogueConcurrencyTests(PostgreSqlFixture fixture)
    : CatalogueIntegrationTestBase(fixture)
{
    [Fact]
    public async Task SaveChangesAsync_ConcurrentCategoryUpdates_ThrowsConflictException()
    {
        var category = await SeedCategoryAsync();

        await using var contextA = CreateDbContext();
        await using var contextB = CreateDbContext();

        var repositoryA = new CategoryRepository(contextA);
        var repositoryB = new CategoryRepository(contextB);

        var categoryA = await repositoryA.GetByIdAsync(
            category.Id);

        var categoryB = await repositoryB.GetByIdAsync(
            category.Id);

        Assert.NotNull(categoryA);
        Assert.NotNull(categoryB);

        categoryA.Rename("Mobile Phones");
        categoryB.Rename("Mobile Devices");

        await contextA.SaveChangesAsync();

        await Assert.ThrowsAsync<ConflictException>(
            () => contextB.SaveChangesAsync());

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new CategoryRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(category.Id);

        Assert.NotNull(result);
        Assert.Equal("Mobile Phones", result.Name);
    }

    [Fact]
    public async Task SaveChangesAsync_ConcurrentPriceUpdates_ThrowsConflictException()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(category.Id);

        await using var contextA = CreateDbContext();
        await using var contextB = CreateDbContext();

        var repositoryA = new ProductRepository(contextA);
        var repositoryB = new ProductRepository(contextB);

        var productA = await repositoryA.GetByIdAsync(
            product.Id);

        var productB = await repositoryB.GetByIdAsync(
            product.Id);

        Assert.NotNull(productA);
        Assert.NotNull(productB);

        productA.ChangePrice(
            new Money(74999m, "INR"),
            TestTimestamp.AddMinutes(10));

        productB.ChangePrice(
            new Money(69999m, "INR"),
            TestTimestamp.AddMinutes(20));

        await contextA.SaveChangesAsync();

        await Assert.ThrowsAsync<ConflictException>(
            () => contextB.SaveChangesAsync());

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new ProductRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(74999m, result.Price.Amount);
    }

    [Fact]
    public async Task SaveChangesAsync_ConcurrentSpecificationChanges_ThrowsConflictException()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(category.Id);

        await using var contextA = CreateDbContext();
        await using var contextB = CreateDbContext();

        var repositoryA = new ProductRepository(contextA);
        var repositoryB = new ProductRepository(contextB);

        var productA = await repositoryA.GetByIdAsync(
            product.Id);

        var productB = await repositoryB.GetByIdAsync(
            product.Id);

        Assert.NotNull(productA);
        Assert.NotNull(productB);

        // Use the same timestamp to verify that
        // aggregate concurrency is enforced even when
        // UpdatedAt does not change.
        productA.AddSpecification(
            new Specification("RAM", "12 GB"),
            TestTimestamp);

        productB.AddSpecification(
            new Specification("Storage", "256 GB"),
            TestTimestamp);

        await contextA.SaveChangesAsync();

        await Assert.ThrowsAsync<ConflictException>(
            () => contextB.SaveChangesAsync());

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new ProductRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(product.Id);

        Assert.NotNull(result);

        var specification =
            Assert.Single(result.Specifications);

        Assert.Equal("RAM", specification.Name);
        Assert.Equal("12 GB", specification.Value);
    }

    [Fact]
    public async Task SaveChangesAsync_ConcurrentPriceAndSpecificationChanges_ThrowsConflictException()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(category.Id);

        await using var contextA = CreateDbContext();
        await using var contextB = CreateDbContext();

        var repositoryA = new ProductRepository(contextA);
        var repositoryB = new ProductRepository(contextB);

        var productA = await repositoryA.GetByIdAsync(
            product.Id);

        var productB = await repositoryB.GetByIdAsync(
            product.Id);

        Assert.NotNull(productA);
        Assert.NotNull(productB);

        productA.ChangePrice(
            new Money(74999m, "INR"),
            TestTimestamp.AddMinutes(10));

        productB.AddSpecification(
            new Specification("RAM", "12 GB"),
            TestTimestamp.AddMinutes(20));

        await contextA.SaveChangesAsync();

        await Assert.ThrowsAsync<ConflictException>(
            () => contextB.SaveChangesAsync());

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new ProductRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(74999m, result.Price.Amount);
        Assert.Empty(result.Specifications);
    }
}