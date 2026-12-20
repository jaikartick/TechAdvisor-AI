using TechAdvisorAI.Domain.Orders.Entities;
namespace TechAdvisorAI.Application.Orders.Interfaces;


public interface IOrderRepository
{
    Task<Order?> FindByKeyAsync(Guid customerId, string key, CancellationToken ct);
    Task<Order?> FindAsync(Guid customerId, Guid orderId, CancellationToken ct);
    Task<IReadOnlyList<Order>> ListAsync(Guid customerId, int skip, int take, CancellationToken ct);
    void Add(Order order);
}
