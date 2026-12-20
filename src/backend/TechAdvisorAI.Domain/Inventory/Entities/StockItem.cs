using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Inventory.Entities;


public sealed class StockItem
{
    private StockItem() { }
    public StockItem(Guid productId, int quantity)
    {
        ProductId = Guard.NonEmpty(productId, nameof(productId));
        AvailableQuantity = Guard.NonNegative(quantity, nameof(quantity));
    }
    public Guid ProductId { get; private set; }
    public int AvailableQuantity { get; private set; }
    public int ReservedQuantity { get; private set; }

    public void Receive(int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        if ((long)AvailableQuantity + ReservedQuantity + quantity > int.MaxValue)
            throw new DomainException("Stock capacity exceeded.");
        AvailableQuantity += quantity;
    }

    public void Reserve(int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        if (quantity > AvailableQuantity) throw new DomainException("Insufficient stock.");
        var reserved = checked(ReservedQuantity + quantity);
        AvailableQuantity -= quantity;
        ReservedQuantity = reserved;
    }
    public void Consume(int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        if (quantity > ReservedQuantity) throw new DomainException("Insufficient reserved stock.");
        ReservedQuantity -= quantity;
    }
    public void Release(int quantity)
    {
        Guard.Positive(quantity, nameof(quantity));
        if (quantity > ReservedQuantity) throw new DomainException("Insufficient reserved stock.");
        var available = checked(AvailableQuantity + quantity);
        ReservedQuantity -= quantity;
        AvailableQuantity = available;
    }
}
