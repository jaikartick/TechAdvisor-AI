using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.DTOs;

namespace TechAdvisorAI.Application.Customers.Commands
{
    public sealed record UpsertCustomerCommand(Guid CustomerId, string DisplayName) : ICommand<CustomerDto>;
}
