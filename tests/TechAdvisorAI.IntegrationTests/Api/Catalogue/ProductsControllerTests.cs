using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Api.Catalogue;

[Collection(PostgreSqlCollection.Name)]
public sealed class ProductsControllerTests(PostgreSqlFixture fixture)
    : CatalogueApiTestBase(fixture)
{
    [Fact]
    public async Task CreateProduct_ValidRequest_ReturnsCreated()
    {
        var categoryId = await CreateCategoryAsync();

        using var response = await Client.PostAsJsonAsync(
            "/api/products",
            new
            {
                Name = "Samsung Galaxy S25",
                Slug = "samsung-galaxy-s25",
                Brand = "Samsung",
                Sku = "SAM-S25-256",
                CategoryId = categoryId,
                Amount = 79999m,
                Currency = "INR",
                Description = "Premium smartphone"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var productId = await response.Content
            .ReadFromJsonAsync<Guid>();

        Assert.NotEqual(Guid.Empty, productId);
        Assert.NotNull(response.Headers.Location);

        using var getResponse = await Client.GetAsync(
            response.Headers.Location);

        Assert.Equal(
            HttpStatusCode.OK,
            getResponse.StatusCode);

        var product = await getResponse.Content
            .ReadFromJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.Equal(productId, product.Id);
        Assert.Equal(categoryId, product.CategoryId);
        Assert.Equal("SAM-S25-256", product.Sku);
        Assert.Equal(79999m, product.Amount);
        Assert.Equal("INR", product.Currency);
        Assert.False(product.IsActive);
    }

    [Fact]
    public async Task CreateProduct_DuplicateSku_ReturnsConflict()
    {
        var categoryId = await CreateCategoryAsync();

        await CreateProductAsync(categoryId);

        using var response = await Client.PostAsJsonAsync(
            "/api/products",
            new
            {
                Name = "Another Smartphone",
                Slug = "another-smartphone",
                Brand = "Samsung",
                Sku = "SAM-S25-256",
                CategoryId = categoryId,
                Amount = 50000m,
                Currency = "INR"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateProduct_DuplicateSlug_ReturnsConflict()
    {
        var categoryId = await CreateCategoryAsync();

        await CreateProductAsync(categoryId);

        using var response = await Client.PostAsJsonAsync(
            "/api/products",
            new
            {
                Name = "Another Smartphone",
                Slug = "samsung-galaxy-s25",
                Brand = "Samsung",
                Sku = "ANOTHER-SKU",
                CategoryId = categoryId,
                Amount = 50000m,
                Currency = "INR"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateProduct_NonexistentCategory_ReturnsNotFound()
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/products",
            new
            {
                Name = "Samsung Galaxy S25",
                Slug = "samsung-galaxy-s25",
                Brand = "Samsung",
                Sku = "SAM-S25-256",
                CategoryId = Guid.NewGuid(),
                Amount = 79999m,
                Currency = "INR"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateProduct_NegativePrice_ReturnsBadRequest()
    {
        var categoryId = await CreateCategoryAsync();

        using var response = await Client.PostAsJsonAsync(
            "/api/products",
            new
            {
                Name = "Samsung Galaxy S25",
                Slug = "samsung-galaxy-s25",
                Brand = "Samsung",
                Sku = "SAM-S25-256",
                CategoryId = categoryId,
                Amount = -100m,
                Currency = "INR"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetProductById_ActiveProduct_ReturnsOk()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId,
            activate: true);

        using var response = await Client.GetAsync(
            $"/api/products/{productId}");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var product = await response.Content
            .ReadFromJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.Equal(productId, product.Id);
        Assert.True(product.IsActive);
    }

    [Fact]
    public async Task GetProductById_InactiveProduct_ReturnsNotFound()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        using var response = await Client.GetAsync(
            $"/api/products/{productId}");

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetProductById_IncludeInactive_ReturnsOk()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        var product = await GetProductAsync(productId);

        Assert.False(product.IsActive);
    }

    [Fact]
    public async Task GetProductById_NonexistentProduct_ReturnsNotFound()
    {
        using var response = await Client.GetAsync(
            $"/api/products/{Guid.NewGuid()}");

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateProduct_ValidRequest_ReturnsNoContent()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        using var response = await Client.PutAsJsonAsync(
            $"/api/products/{productId}",
            new
            {
                Name = "Samsung Galaxy S25 Updated",
                Slug = "samsung-galaxy-s25-updated",
                Brand = "Samsung",
                Description = "Updated description"
            });

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var product = await GetProductAsync(productId);

        Assert.Equal(
            "Samsung Galaxy S25 Updated",
            product.Name);

        Assert.Equal(
            "samsung-galaxy-s25-updated",
            product.Slug);

        Assert.Equal(
            "Updated description",
            product.Description);
    }

    [Fact]
    public async Task ChangeProductPrice_ValidPrice_ReturnsNoContent()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        using var response = await Client.PatchAsJsonAsync(
            $"/api/products/{productId}/price",
            new
            {
                Amount = 74999m,
                Currency = "INR"
            });

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var product = await GetProductAsync(productId);

        Assert.Equal(74999m, product.Amount);
        Assert.Equal("INR", product.Currency);
    }

    [Fact]
    public async Task ChangeProductPrice_InvalidCurrency_ReturnsBadRequest()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        using var response = await Client.PatchAsJsonAsync(
            $"/api/products/{productId}/price",
            new
            {
                Amount = 74999m,
                Currency = "123"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.BadRequest);

        var product = await GetProductAsync(productId);

        Assert.Equal(79999m, product.Amount);
        Assert.Equal("INR", product.Currency);
    }

    [Fact]
    public async Task ActivateProduct_InactiveProduct_ReturnsNoContent()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        await ActivateProductAsync(productId);

        var product = await Client
            .GetFromJsonAsync<ProductDto>(
                $"/api/products/{productId}");

        Assert.NotNull(product);
        Assert.True(product.IsActive);
    }

    [Fact]
    public async Task DeactivateProduct_ActiveProduct_ReturnsNoContent()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId,
            activate: true);

        using var response = await Client.PatchAsync(
            $"/api/products/{productId}/deactivate",
            null);

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        using var getResponse = await Client.GetAsync(
            $"/api/products/{productId}");

        await AssertProblemDetailsAsync(
            getResponse,
            HttpStatusCode.NotFound);

        var product = await GetProductAsync(productId);

        Assert.False(product.IsActive);
    }

    [Fact]
    public async Task AddSpecification_ValidRequest_ReturnsNoContent()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        await AddSpecificationAsync(
            productId,
            "RAM",
            "12 GB");

        var product = await GetProductAsync(productId);

        var specification =
            Assert.Single(product.Specifications);

        Assert.Equal("RAM", specification.Name);
        Assert.Equal("12 GB", specification.Value);
    }

    [Fact]
    public async Task AddSpecification_DuplicateName_ReturnsBadRequest()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        await AddSpecificationAsync(
            productId,
            "RAM",
            "12 GB");

        using var response = await Client.PostAsJsonAsync(
            $"/api/products/{productId}/specifications",
            new
            {
                Name = "ram",
                Value = "16 GB"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.BadRequest);

        var product = await GetProductAsync(productId);

        var specification =
            Assert.Single(product.Specifications);

        Assert.Equal("12 GB", specification.Value);
    }

    [Fact]
    public async Task UpdateSpecification_ExistingSpecification_ReturnsNoContent()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        await AddSpecificationAsync(
            productId,
            "RAM",
            "12 GB");

        using var response = await Client.PutAsJsonAsync(
            $"/api/products/{productId}/specifications/RAM",
            new
            {
                Value = "16 GB"
            });

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var product = await GetProductAsync(productId);

        var specification =
            Assert.Single(product.Specifications);

        Assert.Equal("RAM", specification.Name);
        Assert.Equal("16 GB", specification.Value);
    }

    [Fact]
    public async Task RemoveSpecification_ExistingSpecification_ReturnsNoContent()
    {
        var categoryId = await CreateCategoryAsync();

        var productId = await CreateProductAsync(
            categoryId);

        await AddSpecificationAsync(
            productId,
            "RAM",
            "12 GB");

        using var response = await Client.DeleteAsync(
            $"/api/products/{productId}/specifications/RAM");

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var product = await GetProductAsync(productId);

        Assert.Empty(product.Specifications);
    }

    [Fact]
    public async Task SearchProducts_DefaultFilter_ReturnsActiveProducts()
    {
        await SeedSearchDataAsync();

        using var response = await Client.GetAsync(
            "/api/products");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var result = document.RootElement;

        Assert.Equal(
            2,
            result.GetProperty("totalCount").GetInt32());

        foreach (var item in result
                     .GetProperty("items")
                     .EnumerateArray())
        {
            Assert.True(
                item.GetProperty("isActive").GetBoolean());
        }
    }

    [Fact]
    public async Task SearchProducts_IncludeInactive_ReturnsAllProducts()
    {
        await SeedSearchDataAsync();

        using var response = await Client.GetAsync(
            "/api/products?includeInactive=true");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.Equal(
            3,
            document.RootElement
                .GetProperty("totalCount")
                .GetInt32());
    }

    [Fact]
    public async Task SearchProducts_CombinedFilters_ReturnsMatchingProduct()
    {
        var categoryId = await SeedSearchDataAsync();

        var url =
            "/api/products" +
            "?searchTerm=samsung" +
            $"&categoryId={categoryId}" +
            "&minPrice=50000" +
            "&maxPrice=90000" +
            "&currency=INR" +
            "&pageNumber=1" +
            "&pageSize=10";

        using var response = await Client.GetAsync(url);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var result = document.RootElement;

        Assert.Equal(
            1,
            result.GetProperty("totalCount").GetInt32());

        var items = result.GetProperty("items");

        Assert.Equal(1, items.GetArrayLength());

        Assert.Equal(
            "SAM-S25-256",
            items[0].GetProperty("sku").GetString());
    }

    [Fact]
    public async Task SearchProducts_PriceSorting_ReturnsSortedProducts()
    {
        await SeedSearchDataAsync();

        using var response = await Client.GetAsync(
            "/api/products?currency=INR" +
            "&sortBy=Price&sortDescending=true");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var prices = document.RootElement
            .GetProperty("items")
            .EnumerateArray()
            .Select(item =>
                item.GetProperty("amount").GetDecimal())
            .ToArray();

        Assert.Equal(
            new[] { 79999m, 54999m },
            prices);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task SearchProducts_InvalidPagination_ReturnsBadRequest(
        int pageNumber,
        int pageSize)
    {
        using var response = await Client.GetAsync(
            $"/api/products?pageNumber={pageNumber}" +
            $"&pageSize={pageSize}");

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.BadRequest);
    }

    private async Task<ProductDto> GetProductAsync(
        Guid productId)
    {
        using var response = await Client.GetAsync(
            $"/api/products/{productId}?includeInactive=true");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var product = await response.Content
            .ReadFromJsonAsync<ProductDto>();

        Assert.NotNull(product);

        return product;
    }

    private async Task AddSpecificationAsync(
        Guid productId,
        string name,
        string value)
    {
        using var response = await Client.PostAsJsonAsync(
            $"/api/products/{productId}/specifications",
            new
            {
                Name = name,
                Value = value
            });

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);
    }

    private async Task<Guid> SeedSearchDataAsync()
    {
        var categoryId = await CreateCategoryAsync();

        await CreateProductAsync(
            categoryId,
            activate: true);

        await CreateProductAsync(
            categoryId,
            name: "OnePlus 15R",
            slug: "oneplus-15r",
            sku: "ONEPLUS-15R",
            brand: "OnePlus",
            amount: 54999m,
            activate: true);

        await CreateProductAsync(
            categoryId,
            name: "Motorola Edge",
            slug: "motorola-edge",
            sku: "MOTO-EDGE",
            brand: "Motorola",
            amount: 39999m,
            activate: false);

        return categoryId;
    }
}