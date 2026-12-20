using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;
using TechAdvisorAI.Application.Orders.Interfaces;
using TechAdvisorAI.Domain.Orders.Entities;

namespace TechAdvisorAI.Application.Orders.Queries
{
    public sealed class GetOrdersQueryHandler(IOrderRepository orderRepository): IQueryHandler<GetOrderQuery, OrderDto>
    {
        public async Task<OrderDto> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken = default)
            => Map(await FindAsync(query.CustomerId, query.OrderId, cancellationToken));

        private async Task<Order> FindAsync(Guid customerId, Guid orderId, CancellationToken ct)
            => await orderRepository.FindAsync(customerId, orderId, ct) ?? throw new NotFoundException("Order not found.");

        private static OrderDto Map(Order order) => new(order.Id, order.CartId, order.Status.ToString(), order.Total,
            order.Currency, order.CreatedAt, order.CancelledAt, order.Items.OrderBy(x => x.ProductId)
                .Select(x => new QuoteLineDto(x.ProductId, x.Sku, x.Name, x.Quantity, x.UnitPrice, x.Currency)).ToArray());
    }
}
