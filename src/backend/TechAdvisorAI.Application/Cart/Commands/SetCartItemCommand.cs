using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Cart.Commands
{
    public sealed record SetCartItemCommand(Guid CustomerId, Guid ProductId, int Quantity, Guid? ExpectedRevision) : ICommand<CartDto>;
}
