using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using TechAdvisorAI.Application;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Infrastructure;
using TechAdvisorAI.Infrastructure.Persistence;
using TechAdvisorAI.Seeder;
using TechAdvisorAI.Seeder.Security;
using TechAdvisorAI.Seeder.Seeders;

var builder = Host.CreateApplicationBuilder(args);

// This console utility must never run as part of API startup or production deployment.
if (!builder.Environment.IsDevelopment())
    throw new InvalidOperationException("Seeding is permitted only in Development.");

if (!bool.TryParse(builder.Configuration["Seeder:Enabled"], out var enabled) || !enabled)
    throw new InvalidOperationException("Explicitly set Seeder__Enabled=true to seed development data.");

var connectionString = builder.Configuration.GetConnectionString("TechAdvisorDb");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("ConnectionStrings__TechAdvisorDb is required.");

var target = new NpgsqlConnectionStringBuilder(connectionString);
var expectedDatabase = builder.Configuration["Seeder:ExpectedDatabase"];

if (string.IsNullOrWhiteSpace(expectedDatabase) ||
    !string.Equals(target.Database, expectedDatabase, StringComparison.Ordinal))
    throw new InvalidOperationException("Seeder__ExpectedDatabase must match the configured database name.");

// Permit only the established local Docker PostgreSQL endpoints.
// In particular, reject localhost:5432 (the separate host database).
var hostName = target.Host;
var allowedTarget =
    ((string.Equals(hostName, "localhost", StringComparison.OrdinalIgnoreCase) ||
      string.Equals(hostName, "127.0.0.1", StringComparison.Ordinal) ||
      string.Equals(hostName, "::1", StringComparison.Ordinal)) && target.Port is 5433 or 5432 ||
    (string.Equals(hostName, "db", StringComparison.OrdinalIgnoreCase) && target.Port == 5432));

if (!allowedTarget)
    throw new InvalidOperationException("Expected Docker PostgreSQL at localhost:5433 or db:5432.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<ICurrentUserService, SeederCurrentUserService>();
builder.Services.AddScoped<CategorySeeder>();
builder.Services.AddScoped<ProductSeeder>();
builder.Services.AddScoped<InventorySeeder>();
builder.Services.AddScoped<CustomerSeeder>();
builder.Services.AddScoped<DatabaseSeeder>();

using var host = builder.Build();
using var cancellation = new CancellationTokenSource();

ConsoleCancelEventHandler onCancel = (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};

Console.CancelKeyPress += onCancel;

try
{
    await using var scope = host.Services.CreateAsyncScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseSeeder");

    // Never log the connection string or its password.
    logger.LogInformation("Development seed target: {Host}:{Port}/{Database}",
        hostName, target.Port, target.Database);

    var db = services.GetRequiredService<TechAdvisorDbContext>();
    if (!await db.Database.CanConnectAsync(cancellation.Token))
        throw new InvalidOperationException("Cannot connect to the development PostgreSQL database.");

    // Migrations are owned by the existing migration bundle, not this seeder.
    await services.GetRequiredService<DatabaseSeeder>().RunAsync(cancellation.Token);
    return 0;
}
catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
{
    Console.Error.WriteLine("Seeding cancelled. Successfully committed records will be skipped on the next run.");
    return 130;
}
finally
{
    Console.CancelKeyPress -= onCancel;
}
