using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using CartDomain = TechAdvisorAI.Domain.Cart.Entities.Cart;

namespace TechAdvisorAI.Application.Cart.Commands
{
    public sealed class RemoveCartItemCommandHandler(ICartRepository repository, IUnitOfWork uow, TimeProvider time)
        : ICommandHandler<RemoveCartItemCommand, CartDto>
    {

        public async Task<CartDto> HandleAsync(RemoveCartItemCommand command, CancellationToken cancellationToken = default)
        {
            var cart = await repository.FindByCustomerAsync(command.CustomerId, cancellationToken) ?? throw new NotFoundException("Cart not found.");

            if (cart.Revision != command.ExpectedRevision) throw new ConflictException("Cart changed. Reload it.");
            
            cart.Remove(command.ProductId, time.GetUtcNow());
            await uow.SaveChangesAsync(cancellationToken);

            return Map(cart);
        }

        private static CartDto Map(CartDomain c) =>
            new(c.Id, c.CustomerId, c.Revision, c.Items.Select(x => new CartLineDto(x.ProductId, x.Quantity)).ToArray());
    }
}
