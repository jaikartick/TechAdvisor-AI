using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using CartDomain = TechAdvisorAI.Domain.Cart.Entities.Cart;

namespace TechAdvisorAI.Application.Cart.Services
{
    public sealed class CartCheckoutService(ICartRepository cartRepository, TimeProvider time):ICartCheckoutService
    {
        public async Task<CheckoutCartDto> GetAsync(Guid customerId, CancellationToken ct)
        {
            var cart = await FindAsync(customerId, ct);
            return new(cart.Id, cart.CustomerId, cart.Revision,
                cart.Items.Select(x => new CheckoutCartLineDto(x.ProductId, x.Quantity)).ToArray());
        }

        public async Task ClearAsync(Guid customerId, Guid revision, CancellationToken ct)
        {
            var cart = await FindAsync(customerId, ct);
            CheckRevision(cart, revision);
            cart.Clear(time.GetUtcNow());
        }
        private async Task<CartDomain> FindAsync(Guid customerId, CancellationToken ct)
            => await cartRepository.FindByCustomerAsync(customerId, ct) ?? throw new NotFoundException("Cart not found.");
        private static void CheckRevision(CartDomain cart, Guid? revision)
        {
            if (cart.Revision != revision) throw new ConflictException("Cart changed. Reload it.");
        }
    }
}
