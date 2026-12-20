using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Customers.Entities;

public sealed class Customer
{
    private Customer() { }
    public Customer(Guid id, string displayName, DateTimeOffset now)
    {
        Id = Guard.NonEmpty(id, nameof(id));
        ChangeName(displayName, now);
        CreatedAt = now;
    }
    public Guid Id { get; private set; }
    public string DisplayName { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public void ChangeName(string name, DateTimeOffset now)
    {
        DisplayName = Guard.Required(name, nameof(name), 100);
        UpdatedAt = now;
    }
}
