using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Cart.Commands
{
    public sealed record RemoveCartItemCommand(Guid CustomerId, Guid ProductId, Guid ExpectedRevision) : ICommand<CartDto>;
}
