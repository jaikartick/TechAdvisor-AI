using System;
using System.Collections.Generic;
using System.Text;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Domain.Customers.Entities;

namespace TechAdvisorAI.Application.Customers.Services
{
    public class CustomerLookupService(ICustomerRepository customerRepository) : ICustomerLookupService
    {
        public async Task EnsureCustomerExistsAsync(Guid customerId, CancellationToken ct)
        {
            var customer = await customerRepository.FindAsync(customerId, ct);

            if (customer is null)
            {
                throw new NotFoundException("Customer profile not found.");
            }
        }
    }
}
