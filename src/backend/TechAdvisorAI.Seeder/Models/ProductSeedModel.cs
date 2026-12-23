namespace TechAdvisorAI.Seeder.Models;

internal sealed record ProductSeedModel(
    string Name,
    string Slug,
    string Brand,
    string Sku,
    string CategorySlug,
    decimal Amount,
    string Description,
    int InitialQuantity,
    IReadOnlyList<(string Name, string Value)> Specifications);
