using TechAdvisorAI.Domain.Common;
using TechAdvisorAI.Domain.Customers.Entities;

namespace TechAdvisorAI.UnitTests.Domain.Customers;

public sealed class CustomerTests
{
    [Fact]
    public void Constructor_EmptyIdentity_ThrowsDomainException() =>
        Assert.Throws<DomainException>(() => new Customer(Guid.Empty, "Test", DateTimeOffset.UtcNow));

    [Fact]
    public void ChangeName_BlankName_LeavesProfileUnchanged()
    {
        var customer = new Customer(Guid.NewGuid(), "Test", DateTimeOffset.UtcNow);
        Assert.Throws<DomainException>(() => customer.ChangeName(" ", DateTimeOffset.UtcNow));
        Assert.Equal("Test", customer.DisplayName);
    }
}
