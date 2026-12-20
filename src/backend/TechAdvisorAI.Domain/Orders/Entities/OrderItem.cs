using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Orders.Entities;

public sealed class OrderItem
{
    private OrderItem() { }
    public OrderItem(Guid productId, string sku, string name, int quantity, decimal unitPrice, string currency)
    {
        ProductId = Guard.NonEmpty(productId, nameof(productId));
        Sku = Guard.Required(sku, nameof(sku), 50);
        Name = Guard.Required(name, nameof(name), 200);
        Quantity = Guard.Positive(quantity, nameof(quantity));
        UnitPrice = Guard.NonNegative(unitPrice, nameof(unitPrice));
        if (UnitPrice != decimal.Round(UnitPrice, 2) || UnitPrice > 9999999999999999.99m)
            throw new DomainException("Price exceeds supported precision.");
        Currency = Guard.Required(currency, nameof(currency), 3).ToUpperInvariant();
        if (Currency.Length != 3 || Currency.Any(c => c is < 'A' or > 'Z'))
            throw new DomainException("Invalid currency.");
    }
    public Guid ProductId { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string Currency { get; private set; } = string.Empty;
}
