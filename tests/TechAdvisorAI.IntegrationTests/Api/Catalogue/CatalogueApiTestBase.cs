using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using TechAdvisorAI.Infrastructure.Persistence;
using TechAdvisorAI.IntegrationTests.Fixtures;

namespace TechAdvisorAI.IntegrationTests.Api.Catalogue;

public abstract class CatalogueApiTestBase : IAsyncLifetime
{
    protected PostgreSqlFixture Fixture { get; }

    protected TechAdvisorWebApplicationFactory Factory { get; }

    protected HttpClient Client { get; private set; } = null!;

    protected CatalogueApiTestBase(
        PostgreSqlFixture fixture)
    {
        Fixture = fixture;

        Factory = new TechAdvisorWebApplicationFactory(
            fixture);
    }

    public async Task InitializeAsync()
    {
        await Fixture.ResetDatabaseAsync();

        VerifyDatabaseConnection();

        Client = Factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    private void VerifyDatabaseConnection()
    {
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<TechAdvisorDbContext>();

        var actual = new NpgsqlConnectionStringBuilder(
            context.Database.GetDbConnection().ConnectionString);

        var expected = new NpgsqlConnectionStringBuilder(
            Fixture.ConnectionString);

        if (actual.Host != expected.Host ||
            actual.Port != expected.Port ||
            actual.Database != expected.Database)
        {
            throw new InvalidOperationException(
                "The API is not connected to the test database.");
        }
    }

    public async Task DisposeAsync()
    {
        Client?.Dispose();

        await Factory.DisposeAsync();
    }

    protected async Task<Guid> CreateCategoryAsync(
        string name = "Smartphones",
        string slug = "smartphones")
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/categories",
            new
            {
                Name = name,
                Slug = slug,
                Description = "Test category"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        return await response.Content
            .ReadFromJsonAsync<Guid>();
    }

    protected async Task<Guid> CreateProductAsync(
        Guid categoryId,
        string name = "Samsung Galaxy S25",
        string slug = "samsung-galaxy-s25",
        string sku = "SAM-S25-256",
        string brand = "Samsung",
        decimal amount = 79999m,
        bool activate = false)
    {
        using var response = await Client.PostAsJsonAsync(
            "/api/products",
            new
            {
                Name = name,
                Slug = slug,
                Brand = brand,
                Sku = sku,
                CategoryId = categoryId,
                Amount = amount,
                Currency = "INR",
                Description = "Test product"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var productId = await response.Content
            .ReadFromJsonAsync<Guid>();

        if (activate)
        {
            await ActivateProductAsync(productId);
        }

        return productId;
    }

    protected async Task ActivateProductAsync(Guid productId)
    {
        using var response = await Client.PatchAsync(
            $"/api/products/{productId}/activate",
            null);

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);
    }

    protected static async Task AssertProblemDetailsAsync(
        HttpResponseMessage response,
        HttpStatusCode expectedStatus)
    {
        Assert.Equal(expectedStatus, response.StatusCode);

        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content
            .ReadFromJsonAsync<ProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal((int)expectedStatus, problem.Status);
        Assert.False(string.IsNullOrWhiteSpace(problem.Title));
    }
}