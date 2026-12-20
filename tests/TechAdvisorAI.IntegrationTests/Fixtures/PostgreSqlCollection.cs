namespace TechAdvisorAI.IntegrationTests.Fixtures;

[CollectionDefinition(
    Name,
    DisableParallelization = true)]
public sealed class PostgreSqlCollection
    : ICollectionFixture<PostgreSqlFixture>
{
    public const string Name = "PostgreSQL Integration Tests";
}