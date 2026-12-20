using CartDomain = TechAdvisorAI.Domain.Cart.Entities.Cart;

namespace TechAdvisorAI.Application.Cart.Interfaces
{
    public interface ICartRepository
    {
        Task<CartDomain?> FindByCustomerAsync(Guid customerId, CancellationToken ct);
        void Add(CartDomain cart);
    }
}
