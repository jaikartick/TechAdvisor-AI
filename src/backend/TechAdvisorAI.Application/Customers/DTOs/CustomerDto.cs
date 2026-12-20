namespace TechAdvisorAI.Application.Customers.DTOs
{
    public sealed record CustomerDto(Guid Id, string DisplayName, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
}
