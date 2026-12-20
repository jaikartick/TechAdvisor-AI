using System;
using System.Collections.Generic;
using System.Text;

namespace TechAdvisorAI.Application.Customers.Interfaces
{
    public interface ICustomerLookupService
    {
        Task EnsureCustomerExistsAsync(Guid customerId, CancellationToken ct);
    }
}
