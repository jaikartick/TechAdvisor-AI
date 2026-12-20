using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;

namespace TechAdvisorAI.Application.Orders.Commands
{
    public sealed record CheckoutCommand(Guid CustomerId, Guid CartId, Guid Revision, string Fingerprint,
    string IdempotencyKey, bool Confirmed) : ICommand<OrderDto>;

}
