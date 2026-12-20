using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Cart.Queries
{
    public sealed record GetCartQuery(Guid CustomerId) : IQuery<CartDto?>;
}
