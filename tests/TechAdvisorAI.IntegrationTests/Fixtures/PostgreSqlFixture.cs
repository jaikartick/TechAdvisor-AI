using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace TechAdvisorAI.IntegrationTests.Fixtures;

public sealed class PostgreSqlFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("techadvisor_ai_test")
            .WithUsername("postgres")
            .WithPassword("integration_test_password")
            .Build();

    public string ConnectionString =>
        _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var context = CreateDbContext();

        await context.Database.MigrateAsync();
    }

    public TechAdvisorDbContext CreateDbContext()
    {
        var options =
            new DbContextOptionsBuilder<TechAdvisorDbContext>()
                .UseNpgsql(ConnectionString)
                .Options;

        return new TechAdvisorDbContext(options);
    }

    public async Task ResetDatabaseAsync()
    {
        await using var context = CreateDbContext();

        await context.Database.ExecuteSqlRawAsync(
            """
            TRUNCATE TABLE
                catalogue.product_specifications,
                catalogue.products,
                catalogue.categories
            RESTART IDENTITY CASCADE;
            """);
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}