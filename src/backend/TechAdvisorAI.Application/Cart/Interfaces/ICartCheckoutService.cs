using TechAdvisorAI.Application.Cart.DTOs;

namespace TechAdvisorAI.Application.Cart.Interfaces
{
    public interface ICartCheckoutService
    {
        Task ClearAsync(Guid customerId, Guid revision, CancellationToken ct);
        Task<CheckoutCartDto> GetAsync(Guid customerId, CancellationToken ct);
    }
}
