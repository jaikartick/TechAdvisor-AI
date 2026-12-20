using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;
using TechAdvisorAI.Application.Orders.Interfaces;
using TechAdvisorAI.Domain.Orders.Entities;

namespace TechAdvisorAI.Application.Orders.Commands
{
    public sealed class CancelOrderCommandHandler(IOrderRepository orderRepository, IInventoryCheckoutService inventoryCheckoutService, 
        ITransactionManager transaction, IUnitOfWork uow, TimeProvider time) 
        : ICommandHandler<CancelOrderCommand, OrderDto>
    {
        public Task<OrderDto> HandleAsync(CancelOrderCommand command, CancellationToken cancellationToken = default)
            => transaction.ExecuteAsync(async ct =>
            {
                var order = await orderRepository.FindAsync(command.CustomerId, command.OrderId, ct) ?? throw new NotFoundException("Order not found.");
                if (order.Status == OrderStatus.Cancelled) return Map(order);
                await inventoryCheckoutService.ReturnAsync(order.Id, command.CustomerId,
                    order.Items.ToDictionary(x => x.ProductId, x => x.Quantity), ct);
                order.Cancel(time.GetUtcNow());
                await uow.SaveChangesAsync(ct);
                return Map(order);
            }, cancellationToken);

        private static OrderDto Map(Order order) => new(order.Id, order.CartId, order.Status.ToString(), order.Total,
            order.Currency, order.CreatedAt, order.CancelledAt, order.Items.OrderBy(x => x.ProductId)
                .Select(x => new QuoteLineDto(x.ProductId, x.Sku, x.Name, x.Quantity, x.UnitPrice, x.Currency)).ToArray());
    }
}
