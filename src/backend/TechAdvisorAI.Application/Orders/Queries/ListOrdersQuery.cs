using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;

namespace TechAdvisorAI.Application.Orders.Queries
{
    public sealed record ListOrdersQuery(Guid CustomerId, int Page = 1, int PageSize = 20) : IQuery<IReadOnlyList<OrderDto>>;

}
