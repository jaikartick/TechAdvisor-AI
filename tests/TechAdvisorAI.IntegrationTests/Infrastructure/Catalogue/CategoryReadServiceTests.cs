using TechAdvisorAI.Application.Common.Models;
using TechAdvisorAI.Infrastructure.Catalogue.ReadServices;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Infrastructure.Catalogue;

[Collection(PostgreSqlCollection.Name)]
public sealed class CategoryReadServiceTests(PostgreSqlFixture fixture)
    : CatalogueIntegrationTestBase(fixture)
{
    [Fact]
    public async Task GetByIdAsync_ExistingCategory_ReturnsProjectedDto()
    {
        var category = await SeedCategoryAsync();

        await using var context = CreateDbContext();

        var readService = new CategoryReadService(context);

        var result = await readService.GetByIdAsync(
            category.Id);

        Assert.NotNull(result);
        Assert.Equal(category.Id, result.Id);
        Assert.Equal(category.Name, result.Name);
        Assert.Equal(category.Slug, result.Slug);
        Assert.Equal(category.Description, result.Description);

        Assert.Empty(context.ChangeTracker.Entries());
    }

    [Fact]
    public async Task GetByIdAsync_NonexistentCategory_ReturnsNull()
    {
        await using var context = CreateDbContext();

        var readService = new CategoryReadService(context);

        var result = await readService.GetByIdAsync(
            Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetCategoriesAsync_ExistingCategories_ReturnsSortedResults()
    {
        await SeedCategoryAsync("Smartphones", "smartphones");
        await SeedCategoryAsync("Laptops", "laptops");
        await SeedCategoryAsync("Accessories", "accessories");

        await using var context = CreateDbContext();

        var readService = new CategoryReadService(context);

        var result = await readService.GetCategoriesAsync(
            new PaginationRequest(1, 20));

        Assert.Equal(3, result.TotalCount);

        Assert.Equal(
            new[] { "Accessories", "Laptops", "Smartphones" },
            result.Items.Select(category => category.Name));

        Assert.Empty(context.ChangeTracker.Entries());
    }

    [Fact]
    public async Task GetCategoriesAsync_SecondPage_ReturnsCorrectItems()
    {
        await SeedCategoryAsync("Accessories", "accessories");
        await SeedCategoryAsync("Laptops", "laptops");
        await SeedCategoryAsync("Smartphones", "smartphones");
        await SeedCategoryAsync("Tablets", "tablets");
        await SeedCategoryAsync("Televisions", "televisions");

        await using var context = CreateDbContext();

        var readService = new CategoryReadService(context);

        var result = await readService.GetCategoriesAsync(
            new PaginationRequest(2, 2));

        Assert.Equal(5, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(2, result.PageNumber);
        Assert.True(result.HasPreviousPage);
        Assert.True(result.HasNextPage);

        Assert.Equal(
            new[] { "Smartphones", "Tablets" },
            result.Items.Select(category => category.Name));
    }

    [Fact]
    public async Task GetCategoriesAsync_EmptyDatabase_ReturnsEmptyResult()
    {
        await using var context = CreateDbContext();

        var readService = new CategoryReadService(context);

        var result = await readService.GetCategoriesAsync(
            new PaginationRequest(1, 20));

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
    }
}