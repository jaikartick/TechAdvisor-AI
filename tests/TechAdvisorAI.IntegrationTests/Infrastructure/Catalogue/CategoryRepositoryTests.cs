using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Infrastructure.Catalogue.Repositories;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Infrastructure.Catalogue;

[Collection(PostgreSqlCollection.Name)]
public sealed class CategoryRepositoryTests(PostgreSqlFixture fixture)
    : CatalogueIntegrationTestBase(fixture)
{
    [Fact]
    public async Task Add_ValidCategory_PersistsCategory()
    {
        var category = new Category(
            "Laptops",
            "laptops",
            "Portable computers");

        await using (var context = CreateDbContext())
        {
            var repository = new CategoryRepository(context);

            repository.Add(category);

            await context.SaveChangesAsync();
        }

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new CategoryRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(category.Id);

        Assert.NotNull(result);
        Assert.Equal(category.Id, result.Id);
        Assert.Equal("Laptops", result.Name);
        Assert.Equal("laptops", result.Slug);
        Assert.Equal("Portable computers", result.Description);
    }

    [Fact]
    public async Task GetByIdAsync_NonexistentCategory_ReturnsNull()
    {
        await using var context = CreateDbContext();

        var repository = new CategoryRepository(context);

        var result = await repository.GetByIdAsync(
            Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task ExistsByIdAsync_ExistingCategory_ReturnsTrue()
    {
        var category = await SeedCategoryAsync();

        await using var context = CreateDbContext();

        var repository = new CategoryRepository(context);

        Assert.True(
            await repository.ExistsByIdAsync(category.Id));

        Assert.False(
            await repository.ExistsByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task ExistsBySlugAsync_ExistingSlug_ReturnsTrue()
    {
        await SeedCategoryAsync();

        await using var context = CreateDbContext();

        var repository = new CategoryRepository(context);

        Assert.True(
            await repository.ExistsBySlugAsync("smartphones"));

        Assert.False(
            await repository.ExistsBySlugAsync("laptops"));
    }

    [Fact]
    public async Task SaveChangesAsync_DuplicateSlug_ThrowsConflictException()
    {
        await SeedCategoryAsync();

        await using var context = CreateDbContext();

        var repository = new CategoryRepository(context);

        repository.Add(
            new Category(
                "Mobile Phones",
                "smartphones",
                null));

        await Assert.ThrowsAsync<ConflictException>(
            () => context.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveChangesAsync_ModifiedCategory_PersistsChanges()
    {
        var category = await SeedCategoryAsync();

        await using (var context = CreateDbContext())
        {
            var repository = new CategoryRepository(context);

            var existing = await repository.GetByIdAsync(
                category.Id);

            Assert.NotNull(existing);

            existing.UpdateDetails(
                "Mobile Phones",
                "mobile-phones",
                "Updated description");

            await context.SaveChangesAsync();
        }

        await using var verificationContext =
            CreateDbContext();

        var verificationRepository =
            new CategoryRepository(verificationContext);

        var result = await verificationRepository
            .GetByIdAsync(category.Id);

        Assert.NotNull(result);
        Assert.Equal("Mobile Phones", result.Name);
        Assert.Equal("mobile-phones", result.Slug);
        Assert.Equal("Updated description", result.Description);
    }
}