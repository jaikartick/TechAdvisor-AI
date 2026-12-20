using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Api.Catalogue;

[Collection(PostgreSqlCollection.Name)]
public sealed class CategoriesControllerTests(PostgreSqlFixture fixture)
    : CatalogueApiTestBase(fixture)
{
    [Fact]
    public async Task CreateCategory_ValidRequest_ReturnsCreated()
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/categories",
            new
            {
                Name = "Laptops",
                Slug = "laptops",
                Description = "Portable computers"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var categoryId = await response.Content
            .ReadFromJsonAsync<Guid>();

        Assert.NotEqual(Guid.Empty, categoryId);
        Assert.NotNull(response.Headers.Location);

        using var getResponse = await Client.GetAsync(
            response.Headers.Location);

        Assert.Equal(
            HttpStatusCode.OK,
            getResponse.StatusCode);

        var category = await getResponse.Content
            .ReadFromJsonAsync<CategoryDto>();

        Assert.NotNull(category);
        Assert.Equal(categoryId, category.Id);
        Assert.Equal("Laptops", category.Name);
        Assert.Equal("laptops", category.Slug);
        Assert.Equal(
            "Portable computers",
            category.Description);
    }

    [Fact]
    public async Task CreateCategory_DuplicateSlug_ReturnsConflict()
    {
        await CreateCategoryAsync();

        using var response = await Client.PostAsJsonAsync(
            "/api/categories",
            new
            {
                Name = "Mobile Phones",
                Slug = "smartphones"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData("", "smartphones")]
    [InlineData("Smartphones", "")]
    [InlineData("Smartphones", "invalid slug")]
    public async Task CreateCategory_InvalidRequest_ReturnsBadRequest(
        string name,
        string slug)
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/categories",
            new
            {
                Name = name,
                Slug = slug
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetCategoryById_ExistingCategory_ReturnsOk()
    {
        var categoryId = await CreateCategoryAsync();

        using var response = await Client.GetAsync(
            $"/api/categories/{categoryId}");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var category = await response.Content
            .ReadFromJsonAsync<CategoryDto>();

        Assert.NotNull(category);
        Assert.Equal(categoryId, category.Id);
        Assert.Equal("Smartphones", category.Name);
    }

    [Fact]
    public async Task GetCategoryById_NonexistentCategory_ReturnsNotFound()
    {
        using var response = await Client.GetAsync(
            $"/api/categories/{Guid.NewGuid()}");

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetCategories_ValidPagination_ReturnsPagedResult()
    {
        await CreateCategoryAsync(
            "Accessories", "accessories");

        await CreateCategoryAsync(
            "Laptops", "laptops");

        await CreateCategoryAsync(
            "Smartphones", "smartphones");

        using var response = await Client.GetAsync(
            "/api/categories?pageNumber=2&pageSize=2");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var result = document.RootElement;

        Assert.Equal(
            3,
            result.GetProperty("totalCount").GetInt32());

        Assert.Equal(
            2,
            result.GetProperty("totalPages").GetInt32());

        Assert.Equal(
            2,
            result.GetProperty("pageNumber").GetInt32());

        var items = result.GetProperty("items");

        Assert.Equal(1, items.GetArrayLength());

        Assert.Equal(
            "Smartphones",
            items[0].GetProperty("name").GetString());
    }

    [Fact]
    public async Task UpdateCategory_ExistingCategory_ReturnsNoContent()
    {
        var categoryId = await CreateCategoryAsync();

        using var response = await Client.PutAsJsonAsync(
            $"/api/categories/{categoryId}",
            new
            {
                Name = "Mobile Phones",
                Slug = "mobile-phones",
                Description = "Updated category"
            });

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        var category = await Client
            .GetFromJsonAsync<CategoryDto>(
                $"/api/categories/{categoryId}");

        Assert.NotNull(category);
        Assert.Equal("Mobile Phones", category.Name);
        Assert.Equal("mobile-phones", category.Slug);
        Assert.Equal(
            "Updated category",
            category.Description);
    }

    [Fact]
    public async Task UpdateCategory_NonexistentCategory_ReturnsNotFound()
    {
        using var response = await Client.PutAsJsonAsync(
            $"/api/categories/{Guid.NewGuid()}",
            new
            {
                Name = "Mobile Phones",
                Slug = "mobile-phones"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateCategory_DuplicateSlug_ReturnsConflict()
    {
        var categoryId = await CreateCategoryAsync();

        await CreateCategoryAsync(
            "Laptops",
            "laptops");

        using var response = await Client.PutAsJsonAsync(
            $"/api/categories/{categoryId}",
            new
            {
                Name = "Updated Smartphones",
                Slug = "laptops"
            });

        await AssertProblemDetailsAsync(
            response,
            HttpStatusCode.Conflict);

        var category = await Client
            .GetFromJsonAsync<CategoryDto>(
                $"/api/categories/{categoryId}");

        Assert.NotNull(category);
        Assert.Equal("smartphones", category.Slug);
    }
}