namespace TechAdvisorAI.Application.Inventory.Interfaces
{
    public interface IInventoryCheckoutService
    {
        Task<int> AvailableAsync(Guid productId, CancellationToken ct);
        Task AllocateAsync(Guid orderId, Guid customerId, Guid productId, int quantity, CancellationToken ct);
        Task ReturnAsync(Guid orderId, Guid customerId, IReadOnlyDictionary<Guid, int> expected, CancellationToken ct);
    }
}
