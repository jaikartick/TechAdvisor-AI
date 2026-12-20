using TechAdvisorAI.Domain.Common;
using TechAdvisorAI.Domain.Orders.Entities;

namespace TechAdvisorAI.UnitTests.Domain.Ordering;

public sealed class OrderTests
{
    [Fact]
    public void Constructor_ValidLines_CalculatesServerTotal()
    {
        var item = new OrderItem(Guid.NewGuid(), "SKU", "Test", 2, 12.50m, "INR");
        var order = new Order(Guid.NewGuid(), Guid.NewGuid(), "key", new string('A', 64), [item], DateTimeOffset.UtcNow);
        Assert.Equal(25m, order.Total);
        Assert.Equal("INR", order.Currency);
        Assert.Equal(OrderStatus.Placed, order.Status);
    }
    [Fact]
    public void Constructor_MixedCurrency_ThrowsDomainException()
    {
        var items = new[] { new OrderItem(Guid.NewGuid(), "A", "A", 1, 10, "INR"),
            new OrderItem(Guid.NewGuid(), "B", "B", 1, 10, "USD") };
        Assert.Throws<DomainException>(() => new Order(Guid.NewGuid(), Guid.NewGuid(), "key", new string('A', 64), items, DateTimeOffset.UtcNow));
    }
}
