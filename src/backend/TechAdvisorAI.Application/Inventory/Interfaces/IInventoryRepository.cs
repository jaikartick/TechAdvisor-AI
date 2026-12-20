using TechAdvisorAI.Domain.Inventory.Entities;

namespace TechAdvisorAI.Application.Inventory.Interfaces
{
    public interface IInventoryRepository
    {
        Task<StockItem?> FindAsync(Guid productId, CancellationToken ct);
        Task<IReadOnlyList<StockReservation>> FindReservationsAsync(Guid orderId, Guid customerId, CancellationToken ct);
        void Add(StockItem stock);
        void Add(StockReservation reservation);
    }
}
