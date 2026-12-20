using TechAdvisorAI.Domain.Common;
using CartAggregate = TechAdvisorAI.Domain.Cart.Entities.Cart;

namespace TechAdvisorAI.UnitTests.Domain.Cart;

public sealed class CartTests
{
    [Fact]
    public void SetQuantity_ExistingProduct_ChangesSingleLineAndRevision()
    {
        var now = DateTimeOffset.UtcNow;
        var cart = new CartAggregate(Guid.NewGuid(), now);
        var product = Guid.NewGuid();
        cart.SetQuantity(product, 1, now);
        var revision = cart.Revision;
        cart.SetQuantity(product, 3, now);
        Assert.NotEqual(revision, cart.Revision); // same clock instant still updates root
        Assert.Equal(3, Assert.Single(cart.Items).Quantity);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000)]
    public void SetQuantity_InvalidQuantity_ThrowsDomainException(int quantity)
    {
        var cart = new CartAggregate(Guid.NewGuid(), DateTimeOffset.UtcNow);
        Assert.Throws<DomainException>(() => cart.SetQuantity(Guid.NewGuid(), quantity, DateTimeOffset.UtcNow));
        Assert.Empty(cart.Items);
    }
}
