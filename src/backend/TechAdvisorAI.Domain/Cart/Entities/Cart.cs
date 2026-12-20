using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Cart.Entities;

public sealed class Cart
{
    private readonly List<CartItem> _items = [];
    private Cart() { }
    public Cart(Guid customerId, DateTimeOffset now)
    {
        Id = Guid.NewGuid();
        CustomerId = Guard.NonEmpty(customerId, nameof(customerId));
        Touch(now);
    }
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid Revision { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    public void SetQuantity(Guid productId, int quantity, DateTimeOffset now)
    {
        Guard.NonEmpty(productId, nameof(productId));
        if (quantity is < 1 or > 999) throw new DomainException("Quantity must be between 1 and 999.");
        var item = _items.SingleOrDefault(x => x.ProductId == productId);
        if (item is null)
        {
            if (_items.Count >= 100) throw new DomainException("Cart item limit reached.");
            _items.Add(new CartItem(productId, quantity));
        }
        else item.ChangeQuantity(quantity);
        Touch(now);
    }
    public void Remove(Guid productId, DateTimeOffset now)
    {
        var item = _items.SingleOrDefault(x => x.ProductId == productId);
        if (item is null) return;
        _items.Remove(item);
        Touch(now);
    }
    public void Clear(DateTimeOffset now)
    {
        _items.Clear();
        Touch(now);
    }
    private void Touch(DateTimeOffset now)
    {
        Revision = Guid.NewGuid(); // forces root UPDATE even for owned-row-only changes
        UpdatedAt = now;
    }
}
