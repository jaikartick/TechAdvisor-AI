using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Inventory.Entities;


public enum ReservationStatus { Reserved, Consumed, Released, Returned }

public sealed class StockReservation
{
    private StockReservation() { }
    public StockReservation(StockItem stock, Guid orderId, Guid customerId, int quantity, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(stock);
        Id = Guid.NewGuid();
        ProductId = stock.ProductId;
        OrderId = Guard.NonEmpty(orderId, nameof(orderId));
        CustomerId = Guard.NonEmpty(customerId, nameof(customerId));
        Quantity = Guard.Positive(quantity, nameof(quantity));
        CreatedAt = now;
        stock.Reserve(Quantity);
        Status = ReservationStatus.Reserved;
    }
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid CustomerId { get; private set; }
    public int Quantity { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public ReservationStatus Status { get; private set; }

    private void Verify(StockItem stock, Guid orderId, Guid customerId, ReservationStatus expected)
    {
        if (stock.ProductId != ProductId || orderId != OrderId || customerId != CustomerId || Status != expected)
            throw new DomainException("Reservation ownership or state mismatch.");
    }
    public void Consume(StockItem stock, Guid orderId, Guid customerId)
    {
        Verify(stock, orderId, customerId, ReservationStatus.Reserved);
        stock.Consume(Quantity);
        Status = ReservationStatus.Consumed;
    }
    public void Release(StockItem stock, Guid orderId, Guid customerId)
    {
        Verify(stock, orderId, customerId, ReservationStatus.Reserved);
        stock.Release(Quantity);
        Status = ReservationStatus.Released;
    }
    public void Return(StockItem stock, Guid orderId, Guid customerId)
    {
        Verify(stock, orderId, customerId, ReservationStatus.Consumed);
        stock.Receive(Quantity);
        Status = ReservationStatus.Returned;
    }
}
