using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Infrastructure.Catalogue.Repositories;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Infrastructure.Catalogue;

[Collection(PostgreSqlCollection.Name)]
public sealed class ProductRepositoryTests(PostgreSqlFixture fixture)
    : CatalogueIntegrationTestBase(fixture)
{
    [Fact]
    public async Task Add_ValidProduct_PersistsProductAndValueObjects()
    {
        var category = await SeedCategoryAsync();

        var product = new Product(
            "Samsung Galaxy S25",
            "samsung-galaxy-s25",
            "Samsung",
            new Sku("SAM-S25-256"),
            category.Id,
            new Money(79999.50m, "INR"),
            "Premium smartphone",
            TestTimestamp);

        await using (var context = CreateDbContext())
        {
            var repository = new ProductRepository(context);

            repository.Add(product);

            await context.SaveChangesAsync();
        }

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new ProductRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Slug, result.Slug);
        Assert.Equal(product.Brand, result.Brand);
        Assert.Equal(product.Description, result.Description);
        Assert.Equal(category.Id, result.CategoryId);
        Assert.Equal(new Sku("SAM-S25-256"), result.Sku);
        Assert.Equal(new Money(79999.50m, "INR"), result.Price);
        Assert.Equal(TestTimestamp, result.CreatedAt);
        Assert.Equal(TestTimestamp, result.UpdatedAt);
        Assert.False(result.IsActive);
    }

    [Fact]
    public async Task GetByIdAsync_NonexistentProduct_ReturnsNull()
    {
        await using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        var result = await repository.GetByIdAsync(
            Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task ExistsBySkuAsync_ExistingSku_ReturnsTrue()
    {
        var category = await SeedCategoryAsync();

        await SeedProductAsync(category.Id);

        await using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        Assert.True(
            await repository.ExistsBySkuAsync(
                new Sku("sam-s25-256")));

        Assert.False(
            await repository.ExistsBySkuAsync(
                new Sku("UNKNOWN-SKU")));
    }

    [Fact]
    public async Task ExistsBySlugAsync_ExistingSlug_ReturnsTrue()
    {
        var category = await SeedCategoryAsync();

        await SeedProductAsync(category.Id);

        await using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        Assert.True(
            await repository.ExistsBySlugAsync(
                "samsung-galaxy-s25"));

        Assert.False(
            await repository.ExistsBySlugAsync(
                "unknown-product"));
    }

    [Fact]
    public async Task SaveChangesAsync_DuplicateSku_ThrowsConflictException()
    {
        var category = await SeedCategoryAsync();

        await SeedProductAsync(category.Id);

        await using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        var duplicate = new Product(
            "Another Smartphone",
            "another-smartphone",
            "Samsung",
            new Sku("SAM-S25-256"),
            category.Id,
            new Money(50000m, "INR"),
            null,
            TestTimestamp);

        repository.Add(duplicate);

        await Assert.ThrowsAsync<ConflictException>(
            () => context.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveChangesAsync_DuplicateSlug_ThrowsConflictException()
    {
        var category = await SeedCategoryAsync();

        await SeedProductAsync(category.Id);

        await using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        var duplicate = new Product(
            "Another Smartphone",
            "samsung-galaxy-s25",
            "Samsung",
            new Sku("ANOTHER-SKU"),
            category.Id,
            new Money(50000m, "INR"),
            null,
            TestTimestamp);

        repository.Add(duplicate);

        await Assert.ThrowsAsync<ConflictException>(
            () => context.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveChangesAsync_InvalidCategory_ThrowsConflictException()
    {
        await using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        var product = new Product(
            "Samsung Galaxy S25",
            "samsung-galaxy-s25",
            "Samsung",
            new Sku("SAM-S25-256"),
            Guid.NewGuid(),
            new Money(79999m, "INR"),
            null,
            TestTimestamp);

        repository.Add(product);

        await Assert.ThrowsAsync<ConflictException>(
            () => context.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveChangesAsync_ChangedPrice_PersistsMoney()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(category.Id);

        var updatedAt = TestTimestamp.AddHours(1);

        await using (var context = CreateDbContext())
        {
            var repository = new ProductRepository(context);

            var existing = await repository.GetByIdAsync(
                product.Id);

            Assert.NotNull(existing);

            existing.ChangePrice(
                new Money(74999.50m, "INR"),
                updatedAt);

            await context.SaveChangesAsync();
        }

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new ProductRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(74999.50m, result.Price.Amount);
        Assert.Equal("INR", result.Price.Currency);
        Assert.Equal(updatedAt, result.UpdatedAt);
    }

    [Fact]
    public async Task GetByIdAsync_ProductWithSpecifications_LoadsOwnedCollection()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(
            category.Id,
            includeSpecifications: true);

        await using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        var result = await repository.GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(2, result.Specifications.Count);

        Assert.Contains(
            result.Specifications,
            specification =>
                specification.Name == "RAM" &&
                specification.Value == "12 GB");

        Assert.Contains(
            result.Specifications,
            specification =>
                specification.Name == "Storage" &&
                specification.Value == "256 GB");
    }

    [Fact]
    public async Task SaveChangesAsync_AddedSpecification_PersistsSpecification()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(category.Id);

        await using (var context = CreateDbContext())
        {
            var repository = new ProductRepository(context);

            var existing = await repository.GetByIdAsync(
                product.Id);

            Assert.NotNull(existing);

            existing.AddSpecification(
                new Specification("RAM", "12 GB"),
                TestTimestamp.AddMinutes(10));

            await context.SaveChangesAsync();
        }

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
    public async Task SaveChangesAsync_UpdatedSpecification_PersistsNewValue()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(
            category.Id,
            includeSpecifications: true);

        await using (var context = CreateDbContext())
        {
            var repository = new ProductRepository(context);

            var existing = await repository.GetByIdAsync(
                product.Id);

            Assert.NotNull(existing);

            existing.UpdateSpecification(
                "RAM",
                "16 GB",
                TestTimestamp.AddMinutes(10));

            await context.SaveChangesAsync();
        }

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new ProductRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal(2, result.Specifications.Count);

        Assert.Single(result.Specifications, item => item.Name == "RAM" && item.Value == "16 GB");
    }

    [Fact]
    public async Task SaveChangesAsync_RemovedSpecification_DeletesOwnedRow()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(
            category.Id,
            includeSpecifications: true);

        await using (var context = CreateDbContext())
        {
            var repository = new ProductRepository(context);

            var existing = await repository.GetByIdAsync(
                product.Id);

            Assert.NotNull(existing);

            existing.RemoveSpecification(
                "RAM",
                TestTimestamp.AddMinutes(10));

            await context.SaveChangesAsync();
        }

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new ProductRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(product.Id);

        Assert.NotNull(result);

        var specification =
            Assert.Single(result.Specifications);

        Assert.Equal("Storage", specification.Name);
    }

    [Fact]
    public async Task SaveChangesAsync_DeactivatedProduct_PersistsInactiveState()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(category.Id);

        await using (var context = CreateDbContext())
        {
            var repository = new ProductRepository(context);

            var existing = await repository.GetByIdAsync(
                product.Id);

            Assert.NotNull(existing);

            existing.Deactivate(
                TestTimestamp.AddMinutes(10));

            await context.SaveChangesAsync();
        }

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new ProductRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.False(result.IsActive);
    }
}