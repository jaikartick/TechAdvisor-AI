using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;

namespace TechAdvisorAI.Application.Orders.Queries
{
    public sealed record GetCheckoutQuoteQuery(Guid CustomerId) : IQuery<CheckoutQuoteDto>;
}
