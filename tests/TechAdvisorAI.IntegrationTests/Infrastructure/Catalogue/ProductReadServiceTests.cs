using TechAdvisorAI.Application.Catalogue.Products.Models;
using TechAdvisorAI.Application.Common.Models;
using TechAdvisorAI.Infrastructure.Catalogue.ReadServices;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Infrastructure.Catalogue;

[Collection(PostgreSqlCollection.Name)]
public sealed class ProductReadServiceTests(PostgreSqlFixture fixture)
    : CatalogueIntegrationTestBase(fixture)
{
    [Fact]
    public async Task GetByIdAsync_ExistingProduct_ReturnsCompleteDto()
    {
        var category = await SeedCategoryAsync();

        var product = await SeedProductAsync(
            category.Id,
            includeSpecifications: true);

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.GetByIdAsync(
            product.Id);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Sku.Value, result.Sku);
        Assert.Equal(product.Price.Amount, result.Amount);
        Assert.Equal(product.Price.Currency, result.Currency);
        Assert.Equal(product.CategoryId, result.CategoryId);
        Assert.True(result.IsActive);
        Assert.Equal(2, result.Specifications.Count);

        Assert.Empty(context.ChangeTracker.Entries());
    }

    [Fact]
    public async Task GetByIdAsync_NonexistentProduct_ReturnsNull()
    {
        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.GetByIdAsync(
            Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task SearchAsync_DefaultFilter_ReturnsOnlyActiveProducts()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(),
            new PaginationRequest(1, 20));

        Assert.Equal(3, result.TotalCount);

        Assert.All(
            result.Items,
            product => Assert.True(product.IsActive));
    }

    [Fact]
    public async Task SearchAsync_NullActiveFilter_ReturnsAllProducts()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(isActive: null),
            new PaginationRequest(1, 20));

        Assert.Equal(4, result.TotalCount);
    }

    [Fact]
    public async Task SearchAsync_InactiveFilter_ReturnsOnlyInactiveProducts()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(isActive: false),
            new PaginationRequest(1, 20));

        var product = Assert.Single(result.Items);

        Assert.False(product.IsActive);
        Assert.Equal("Motorola Edge", product.Name);
    }

    [Theory]
    [InlineData("samsung")]
    [InlineData("SAMSUNG")]
    [InlineData("SaMsUnG")]
    public async Task SearchAsync_SearchTerm_IsCaseInsensitive(
        string searchTerm)
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                searchTerm: searchTerm),
            new PaginationRequest(1, 20));

        var product = Assert.Single(result.Items);

        Assert.Equal("Samsung Galaxy S25", product.Name);
    }

    [Fact]
    public async Task SearchAsync_ExactSku_ReturnsMatchingProduct()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                searchTerm: "sam-s25-256"),
            new PaginationRequest(1, 20));

        var product = Assert.Single(result.Items);

        Assert.Equal("SAM-S25-256", product.Sku);
    }

    [Fact]
    public async Task SearchAsync_CategoryFilter_ReturnsMatchingProducts()
    {
        var categoryId = await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                categoryId: categoryId),
            new PaginationRequest(1, 20));

        Assert.Equal(2, result.TotalCount);

        Assert.All(
            result.Items,
            product => Assert.Equal(
                categoryId,
                product.CategoryId));
    }

    [Fact]
    public async Task SearchAsync_BrandFilter_IsCaseInsensitive()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(brand: "samsung"),
            new PaginationRequest(1, 20));

        var product = Assert.Single(result.Items);

        Assert.Equal("Samsung", product.Brand);
    }

    [Fact]
    public async Task SearchAsync_PriceRange_ReturnsMatchingProducts()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                minPrice: 50000m,
                maxPrice: 90000m,
                currency: "INR"),
            new PaginationRequest(1, 20));

        Assert.Equal(2, result.TotalCount);

        Assert.All(
            result.Items,
            product =>
            {
                Assert.InRange(
                    product.Amount,
                    50000m,
                    90000m);

                Assert.Equal("INR", product.Currency);
            });
    }

    [Fact]
    public async Task SearchAsync_CurrencyFilter_ExcludesOtherCurrencies()
    {
        var categoryId = await SeedSearchDataAsync();

        await SeedProductAsync(
            categoryId,
            name: "USD Smartphone",
            slug: "usd-smartphone",
            sku: "USD-PHONE-001",
            brand: "Test Brand",
            amount: 799m,
            currency: "USD");

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                currency: "USD"),
            new PaginationRequest(1, 20));

        var product = Assert.Single(result.Items);

        Assert.Equal("USD", product.Currency);
        Assert.Equal(799m, product.Amount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SearchAsync_PriceSorting_ReturnsCorrectOrder(
        bool descending)
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                currency: "INR",
                sortBy: ProductSortBy.Price,
                sortDescending: descending),
            new PaginationRequest(1, 20));

        var expected = descending
            ? new[] { 99999m, 79999m, 54999m }
            : new[] { 54999m, 79999m, 99999m };

        Assert.Equal(
            expected,
            result.Items.Select(product => product.Amount));
    }

    [Fact]
    public async Task SearchAsync_SecondPage_ReturnsCorrectProducts()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                sortBy: ProductSortBy.Name),
            new PaginationRequest(2, 2));

        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(2, result.PageNumber);
        Assert.True(result.HasPreviousPage);
        Assert.False(result.HasNextPage);

        var product = Assert.Single(result.Items);

        Assert.Equal("Samsung Galaxy S25", product.Name);
    }

    [Fact]
    public async Task SearchAsync_PercentCharacter_IsTreatedAsLiteral()
    {
        var categoryId = await SeedSearchDataAsync();

        await SeedProductAsync(
            categoryId,
            name: "Phone 100% Edition",
            slug: "phone-100-edition",
            sku: "PHONE-100",
            brand: "Test Brand");

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                searchTerm: "%"),
            new PaginationRequest(1, 20));

        var product = Assert.Single(result.Items);

        Assert.Equal("Phone 100% Edition", product.Name);
    }

    [Fact]
    public async Task SearchAsync_NoMatchingProducts_ReturnsEmptyResult()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        var result = await readService.SearchAsync(
            new ProductSearchFilter(
                searchTerm: "Unknown Product"),
            new PaginationRequest(1, 20));

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task SearchAsync_ValidQuery_DoesNotTrackEntities()
    {
        await SeedSearchDataAsync();

        await using var context = CreateDbContext();

        var readService = new ProductReadService(context);

        await readService.SearchAsync(
            new ProductSearchFilter(),
            new PaginationRequest(1, 20));

        Assert.Empty(context.ChangeTracker.Entries());
    }

    private async Task<Guid> SeedSearchDataAsync()
    {
        var smartphones = await SeedCategoryAsync(
            "Smartphones",
            "smartphones");

        var laptops = await SeedCategoryAsync(
            "Laptops",
            "laptops");

        await SeedProductAsync(
            smartphones.Id,
            name: "Samsung Galaxy S25",
            slug: "samsung-galaxy-s25",
            sku: "SAM-S25-256",
            brand: "Samsung",
            amount: 79999m);

        await SeedProductAsync(
            smartphones.Id,
            name: "OnePlus 15R",
            slug: "oneplus-15r",
            sku: "ONEPLUS-15R",
            brand: "OnePlus",
            amount: 54999m);

        await SeedProductAsync(
            smartphones.Id,
            name: "Motorola Edge",
            slug: "motorola-edge",
            sku: "MOTO-EDGE",
            brand: "Motorola",
            amount: 39999m,
            isActive: false);

        await SeedProductAsync(
            laptops.Id,
            name: "Dell XPS",
            slug: "dell-xps",
            sku: "DELL-XPS",
            brand: "Dell",
            amount: 99999m);

        return smartphones.Id;
    }
}