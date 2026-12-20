using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.DTOs;

namespace TechAdvisorAI.Application.Customers.Queries
{
    public sealed record GetCustomerQuery(Guid CustomerId) : IQuery<CustomerDto>;
}
