using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;

namespace TechAdvisorAI.Application.Orders.Queries
{
    public sealed record GetOrderQuery(Guid CustomerId, Guid OrderId) : IQuery<OrderDto>;
}
