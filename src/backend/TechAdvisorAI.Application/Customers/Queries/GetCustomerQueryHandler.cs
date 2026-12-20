using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.DTOs;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Domain.Customers.Entities;

namespace TechAdvisorAI.Application.Customers.Queries
{
    public sealed class GetCustomerQueryHandler(ICustomerRepository customerRepository): IQueryHandler<GetCustomerQuery, CustomerDto>
    {
        public async Task<CustomerDto> HandleAsync(GetCustomerQuery query, CancellationToken cancellationToken = default)
            => Map(await customerRepository.FindAsync(query.CustomerId, cancellationToken) ?? throw new NotFoundException("Customer profile not found."));

        private static CustomerDto Map(Customer c) => new(c.Id, c.DisplayName, c.CreatedAt, c.UpdatedAt);
    }
}
