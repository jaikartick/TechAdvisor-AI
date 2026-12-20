using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.Interfaces;
using CartDomain = TechAdvisorAI.Domain.Cart.Entities.Cart;

namespace TechAdvisorAI.Application.Cart.Queries
{
    public sealed class GetCartQueryHandler(ICartRepository repository, ICustomerLookupService customers)
        : IQueryHandler<GetCartQuery, CartDto?>
    {
        public async Task<CartDto?> HandleAsync(GetCartQuery query, CancellationToken cancellationToken = default)
        {
            await customers.EnsureCustomerExistsAsync(query.CustomerId, cancellationToken);
            var cart = await repository.FindByCustomerAsync(query.CustomerId, cancellationToken);
            return cart is null ? null : Map(cart);
        }

        private static CartDto Map(CartDomain c) =>
            new(c.Id, c.CustomerId, c.Revision, c.Items.Select(x => new CartLineDto(x.ProductId, x.Quantity)).ToArray());
    }
}
