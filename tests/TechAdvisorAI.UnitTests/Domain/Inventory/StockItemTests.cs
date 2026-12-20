using TechAdvisorAI.Domain.Common;
using TechAdvisorAI.Domain.Inventory.Entities;

namespace TechAdvisorAI.UnitTests.Domain.Inventory;

public sealed class StockItemTests
{
    [Fact]
    public void Reserve_InsufficientQuantity_LeavesStockUnchanged()
    {
        var stock = new StockItem(Guid.NewGuid(), 1);
        Assert.Throws<DomainException>(() => stock.Reserve(2));
        Assert.Equal(1, stock.AvailableQuantity);
        Assert.Equal(0, stock.ReservedQuantity);
    }
    [Fact]
    public void Consume_WrongOwner_LeavesReservationIntact()
    {
        var stock = new StockItem(Guid.NewGuid(), 2);
        var order = Guid.NewGuid();
        var customer = Guid.NewGuid();
        var reservation = new StockReservation(stock, order, customer, 2, DateTimeOffset.UtcNow);
        Assert.Throws<DomainException>(() => reservation.Consume(stock, order, Guid.NewGuid()));
        Assert.Equal(ReservationStatus.Reserved, reservation.Status);
        Assert.Equal(2, stock.ReservedQuantity);
    }
    [Fact]
    public void Return_ConsumedReservation_RestoresStockExactlyOnce()
    {
        var stock = new StockItem(Guid.NewGuid(), 2);
        var order = Guid.NewGuid();
        var customer = Guid.NewGuid();
        var reservation = new StockReservation(stock, order, customer, 1, DateTimeOffset.UtcNow);
        reservation.Consume(stock, order, customer);
        Assert.Equal(0, stock.ReservedQuantity);
        reservation.Return(stock, order, customer);
        Assert.Throws<DomainException>(() => reservation.Return(stock, order, customer));
        Assert.Equal(2, stock.AvailableQuantity);
    }
    [Fact]
    public void Release_ReservedStock_RestoresAvailableQuantity()
    {
        var stock = new StockItem(Guid.NewGuid(), 2);
        var order = Guid.NewGuid();
        var customer = Guid.NewGuid();
        var reservation = new StockReservation(stock, order, customer, 2, DateTimeOffset.UtcNow);
        reservation.Release(stock, order, customer);
        Assert.Equal(2, stock.AvailableQuantity);
        Assert.Equal(0, stock.ReservedQuantity);
        Assert.Equal(ReservationStatus.Released, reservation.Status);
    }
}
