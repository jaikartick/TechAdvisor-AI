using Microsoft.Extensions.Logging;
using TechAdvisorAI.Application.Catalogue.Categories.Commands.CreateCategory;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Common.Models;
using TechAdvisorAI.Seeder.Models;

namespace TechAdvisorAI.Seeder.Seeders;

internal sealed class CategorySeeder(
    ICategoryReadService readService,
    ICategoryRepository repository,
    ICommandHandler<CreateCategoryCommand, Guid> createCategory,
    ILogger<CategorySeeder> logger)
{
    public async Task<IReadOnlyDictionary<string, Guid>> SeedAsync(
        IReadOnlyList<CategorySeedModel> seeds, CancellationToken ct)
    {
        var ids = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        var existing = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);

        // Use the actual paginated read contract to recover generated IDs.
        for (var page = 1; ; page++)
        {
            var result = await readService.GetCategoriesAsync(
                new PaginationRequest(page, PaginationRequest.MaximumPageSize), ct);
            foreach (var category in result.Items)
                existing.Add(category.Slug, category.Id);
            if (!result.HasNextPage)
                break;
        }

        var inserted = 0;
        foreach (var seed in seeds)
        {
            ct.ThrowIfCancellationRequested();

            if (!existing.TryGetValue(seed.Slug, out var id))
            {
                // Fail safely if the read view and write repository disagree.
                if (await repository.ExistsBySlugAsync(seed.Slug, ct))
                    throw new InvalidOperationException($"Cannot resolve category ID for '{seed.Slug}'.");

                id = await createCategory.HandleAsync(
                    new CreateCategoryCommand(seed.Name, seed.Slug, seed.Description), ct);
                existing.Add(seed.Slug, id);
                inserted++;
                logger.LogInformation("Created category {Slug}", seed.Slug);
            }

            ids.Add(seed.Slug, id);
        }

        logger.LogInformation("Categories: {Inserted} inserted, {Skipped} skipped.", inserted, seeds.Count - inserted);
        return ids;
    }
}
