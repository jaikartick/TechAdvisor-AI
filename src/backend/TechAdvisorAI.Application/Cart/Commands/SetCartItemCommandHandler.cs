using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.Interfaces;
using CartDomain = TechAdvisorAI.Domain.Cart.Entities.Cart;

namespace TechAdvisorAI.Application.Cart.Commands
{
    public sealed class SetCartItemCommandHandler(ICartRepository repository, ICustomerLookupService customers,
        ICommerceCatalogueReadService commerceCatalogueReadService, IUnitOfWork uow, TimeProvider time)
        : ICommandHandler<SetCartItemCommand, CartDto>
    {
        public async Task<CartDto> HandleAsync(SetCartItemCommand command, CancellationToken cancellationToken = default)
        {
            await customers.EnsureCustomerExistsAsync(command.CustomerId, cancellationToken);
            var products = await commerceCatalogueReadService.GetByIdsAsync([command.ProductId], cancellationToken);
            if (!products.TryGetValue(command.ProductId, out var product) || !product.IsActive)
                throw new NotFoundException("Active product not found.");
            var cart = await repository.FindByCustomerAsync(command.CustomerId, cancellationToken);
            if (cart is null)
            {
                if (command.ExpectedRevision is not null) throw new ConflictException("Cart changed.");
                cart = new CartDomain(command.CustomerId, time.GetUtcNow());
                repository.Add(cart);
            }
            else if (cart.Revision != command.ExpectedRevision) throw new ConflictException("Cart changed. Reload it.");
            cart.SetQuantity(command.ProductId, command.Quantity, time.GetUtcNow());
            await uow.SaveChangesAsync(cancellationToken);
            return Map(cart);
        }

        private static CartDto Map(CartDomain c) =>
            new(c.Id, c.CustomerId, c.Revision, c.Items.Select(x => new CartLineDto(x.ProductId, x.Quantity)).ToArray());
    }
}
