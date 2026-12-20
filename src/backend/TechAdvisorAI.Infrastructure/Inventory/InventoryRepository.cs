using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Domain.Inventory.Entities;
using TechAdvisorAI.Infrastructure.Persistence;
namespace TechAdvisorAI.Infrastructure.Inventory;


public sealed class InventoryRepository(TechAdvisorDbContext db) : IInventoryRepository
{
    public Task<StockItem?> FindAsync(Guid productId, CancellationToken ct) =>
        db.Set<StockItem>().SingleOrDefaultAsync(x => x.ProductId == productId, ct);
    public async Task<IReadOnlyList<StockReservation>> FindReservationsAsync(Guid orderId, Guid customerId, CancellationToken ct) =>
        await db.Set<StockReservation>().Where(x => x.OrderId == orderId && x.CustomerId == customerId).ToListAsync(ct);
    public void Add(StockItem stock) => db.Set<StockItem>().Add(stock);
    public void Add(StockReservation reservation) => db.Set<StockReservation>().Add(reservation);
}
