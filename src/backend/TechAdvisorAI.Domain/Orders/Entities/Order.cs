using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Orders.Entities;

public enum OrderStatus { Placed, Cancelled }

public sealed class Order
{
    private readonly List<OrderItem> _items = [];
    private Order() { }
    public Order(Guid customerId, Guid cartId, string idempotencyKey, string requestHash,
        IEnumerable<OrderItem> items, DateTimeOffset now)
    {
        Id = Guid.NewGuid();
        CustomerId = Guard.NonEmpty(customerId, nameof(customerId));
        CartId = Guard.NonEmpty(cartId, nameof(cartId));
        IdempotencyKey = Guard.Required(idempotencyKey, nameof(idempotencyKey), 100);
        RequestHash = Guard.Required(requestHash, nameof(requestHash), 64);
        _items.AddRange(items);
        if (_items.Count == 0 || _items.Select(x => x.ProductId).Distinct().Count() != _items.Count)
            throw new DomainException("An order requires distinct product lines.");
        Currency = _items[0].Currency;
        if (_items.Any(x => x.Currency != Currency)) throw new DomainException("Mixed currencies are not supported.");
        Total = _items.Sum(x => x.UnitPrice * x.Quantity);
        if (Total > 9999999999999999.99m) throw new DomainException("Order total exceeds storage limit.");
        CreatedAt = now;
        Status = OrderStatus.Placed;
    }
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid CartId { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public string RequestHash { get; private set; } = string.Empty;
    public string Currency { get; private set; } = string.Empty;
    public decimal Total { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public void Cancel(DateTimeOffset now)
    {
        if (Status != OrderStatus.Placed) throw new DomainException("Order is not placed.");
        Status = OrderStatus.Cancelled;
        CancelledAt = now;
    }
}
