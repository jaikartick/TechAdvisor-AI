using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Cart.Entities;

public sealed class CartItem
{
    private CartItem() { }
    internal CartItem(Guid productId, int quantity)
    {
        ProductId = productId;
        ChangeQuantity(quantity);
    }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    internal void ChangeQuantity(int quantity) => Quantity = Guard.Positive(quantity, nameof(quantity));
}
