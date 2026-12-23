using Microsoft.Extensions.Logging;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Domain.Customers.Entities;
using TechAdvisorAI.Seeder.Models;

namespace TechAdvisorAI.Seeder.Seeders;

internal sealed class CustomerSeeder(
    ICustomerRepository repository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<CustomerSeeder> logger)
{
    public async Task SeedAsync(IReadOnlyList<CustomerSeedModel> seeds, CancellationToken ct)
    {
        var inserted = 0;
        foreach (var seed in seeds)
        {
            ct.ThrowIfCancellationRequested();
            if (await repository.FindAsync(seed.Id, ct) is not null)
                continue;

            // UpsertCustomerCommand renames existing profiles; use the same domain
            // constructor as its insert path without allowing updates.
            repository.Add(new Customer(seed.Id, seed.DisplayName, timeProvider.GetUtcNow()));
            await unitOfWork.SaveChangesAsync(ct);
            inserted++;
            logger.LogInformation("Created development customer {CustomerId}", seed.Id);
        }

        logger.LogInformation("Customers: {Inserted} inserted, {Skipped} skipped.", inserted, seeds.Count - inserted);
    }
}
