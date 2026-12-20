using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Orders.Interfaces;
using TechAdvisorAI.Domain.Orders.Entities;
using TechAdvisorAI.Infrastructure.Persistence;
namespace TechAdvisorAI.Infrastructure.Orders;


public sealed class OrderRepository(TechAdvisorDbContext db) : IOrderRepository
{
    public Task<Order?> FindByKeyAsync(Guid customerId, string key, CancellationToken ct) =>
        db.Set<Order>().Include(x => x.Items).SingleOrDefaultAsync(x => x.CustomerId == customerId && x.IdempotencyKey == key, ct);
    public Task<Order?> FindAsync(Guid customerId, Guid orderId, CancellationToken ct) =>
        db.Set<Order>().Include(x => x.Items).SingleOrDefaultAsync(x => x.CustomerId == customerId && x.Id == orderId, ct);
    public async Task<IReadOnlyList<Order>> ListAsync(Guid customerId, int skip, int take, CancellationToken ct) =>
        await db.Set<Order>().AsNoTracking().Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id).Skip(skip).Take(take).Include(x => x.Items).ToListAsync(ct);
    public void Add(Order order) => db.Set<Order>().Add(order);
}
