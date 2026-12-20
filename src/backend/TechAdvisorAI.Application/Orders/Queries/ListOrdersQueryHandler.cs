using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;
using TechAdvisorAI.Application.Orders.Interfaces;
using TechAdvisorAI.Domain.Orders.Entities;

namespace TechAdvisorAI.Application.Orders.Queries
{
    public sealed class ListOrdersQueryHandler(IOrderRepository orderRepository): IQueryHandler<ListOrdersQuery, IReadOnlyList<OrderDto>>
    {
        public async Task<IReadOnlyList<OrderDto>> HandleAsync(ListOrdersQuery query, CancellationToken cancellationToken = default)
        {
            if (query.Page is < 1 or > 100000 || query.PageSize is < 1 or > 100)
                throw new ValidationException("Invalid pagination.");
            var result = await orderRepository.ListAsync(query.CustomerId, (query.Page - 1) * query.PageSize, query.PageSize, cancellationToken);
            return result.Select(Map).ToArray();
        }

        private static OrderDto Map(Order order) => new(order.Id, order.CartId, order.Status.ToString(), order.Total,
            order.Currency, order.CreatedAt, order.CancelledAt, order.Items.OrderBy(x => x.ProductId)
                .Select(x => new QuoteLineDto(x.ProductId, x.Sku, x.Name, x.Quantity, x.UnitPrice, x.Currency)).ToArray());
    }
}
