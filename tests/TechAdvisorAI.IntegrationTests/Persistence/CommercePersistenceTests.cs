using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using TechAdvisorAI.Domain.Orders.Entities;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Domain.Inventory.Entities;
using TechAdvisorAI.Domain.Customers.Entities;
using CartDomain = TechAdvisorAI.Domain.Cart.Entities.Cart;
using TechAdvisorAI.IntegrationTests.Fixtures;
using TechAdvisorAI.Infrastructure.Orders;

namespace TechAdvisorAI.IntegrationTests.Persistence.Commerce;

[Collection(PostgreSqlCollection.Name)]
public sealed class CommercePersistenceTests(PostgreSqlFixture fixture) : IAsyncLifetime
{
    public Task InitializeAsync() => fixture.ResetDatabaseAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task SaveChangesAsync_CompetingStockUpdates_RejectsStaleXmin()
    {
        var productId = await CatalogueSeed.SeedProductAsync(fixture);
        await using (var seed = fixture.CreateDbContext())
        {
            seed.Set<StockItem>().Add(new StockItem(productId, 1));
            await seed.SaveChangesAsync();
        }
        await using var first = fixture.CreateDbContext();
        await using var second = fixture.CreateDbContext();
        var a = await first.Set<StockItem>().SingleAsync(x => x.ProductId == productId);
        var b = await second.Set<StockItem>().SingleAsync(x => x.ProductId == productId);
        a.Reserve(1);
        b.Reserve(1);
        await first.SaveChangesAsync();
        await Assert.ThrowsAsync<ConflictException>(() => second.SaveChangesAsync());
        await using var verify = fixture.CreateDbContext();
        var stock = await verify.Set<StockItem>().SingleAsync(x => x.ProductId == productId);
        Assert.Equal(0, stock.AvailableQuantity);
        Assert.Equal(1, stock.ReservedQuantity);
    }

    [Fact]
    public async Task SaveChangesAsync_CompetingCartLineChanges_RejectsStaleRootXmin()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        var customer = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        await using (var seed = fixture.CreateDbContext())
        {
            seed.Set<Customer>().Add(new Customer(customer, "Test", now));
            var cart = new CartDomain(customer, now);
            cart.SetQuantity(product, 1, now);
            seed.Set<CartDomain>().Add(cart);
            await seed.SaveChangesAsync();
        }
        await using var first = fixture.CreateDbContext();
        await using var second = fixture.CreateDbContext();
        var a = await first.Set<CartDomain>().Include(x => x.Items).SingleAsync(x => x.CustomerId == customer);
        var b = await second.Set<CartDomain>().Include(x => x.Items).SingleAsync(x => x.CustomerId == customer);
        a.SetQuantity(product, 2, now);
        b.SetQuantity(product, 3, now);
        await first.SaveChangesAsync();
        await Assert.ThrowsAsync<ConflictException>(() => second.SaveChangesAsync());
        await using var verify = fixture.CreateDbContext();
        Assert.Equal(2, Assert.Single((await verify.Set<CartDomain>().Include(x => x.Items).SingleAsync(x => x.CustomerId == customer)).Items).Quantity);
    }

    [Fact]
    public async Task ExecuteAsync_FailureAfterSave_RollsBackOrderReservationStockAndCart()
    {
        var product = await CatalogueSeed.SeedProductAsync(fixture);
        var owner = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        await using (var seed = fixture.CreateDbContext())
        {
            seed.Set<Customer>().Add(new Customer(owner, "Test", now));
            var cart = new CartDomain(owner, now);
            cart.SetQuantity(product, 1, now);
            seed.Set<CartDomain>().Add(cart);
            seed.Set<StockItem>().Add(new StockItem(product, 1));
            await seed.SaveChangesAsync();
        }
        await using (var db = fixture.CreateDbContext())
        {
            var tx = new TransactionManager(db, NullLogger<TransactionManager>.Instance);
            await Assert.ThrowsAsync<InvalidOperationException>(() => tx.ExecuteAsync<int>(async ct =>
            {
                var stock = await db.Set<StockItem>().SingleAsync(x => x.ProductId == product, ct);
                var cart = await db.Set<CartDomain>().Include(x => x.Items).SingleAsync(x => x.CustomerId == owner, ct);
                var order = new Order(owner, cart.Id, "rollback", new string('A', 64),
                    [new OrderItem(product, "SKU", "Laptop", 1, 100m, "INR")], now);
                var reservation = new StockReservation(stock, order.Id, owner, 1, now);
                reservation.Consume(stock, order.Id, owner);
                db.Set<Order>().Add(order);
                db.Set<StockReservation>().Add(reservation);
                cart.Clear(now);
                await db.SaveChangesAsync(ct);
                throw new InvalidOperationException("Injected failure before commit.");
            }, CancellationToken.None));
        }
        await using var verify = fixture.CreateDbContext();

        Assert.False(await verify.Set<Order>().AnyAsync(x => x.CustomerId == owner));
        Assert.False(await verify.Set<StockReservation>().AnyAsync(x => x.CustomerId == owner));
        Assert.Equal(1, (await verify.Set<StockItem>().SingleAsync(x => x.ProductId == product)).AvailableQuantity);
        var persistedCart = await verify.Set<CartDomain>().Include(x => x.Items).SingleAsync(x => x.CustomerId == owner);
        Assert.Single(persistedCart.Items);
    }
}
