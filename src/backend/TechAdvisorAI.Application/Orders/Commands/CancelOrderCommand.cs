using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;

namespace TechAdvisorAI.Application.Orders.Commands
{
    public sealed record CancelOrderCommand(Guid CustomerId, Guid OrderId) : ICommand<OrderDto>;

}
