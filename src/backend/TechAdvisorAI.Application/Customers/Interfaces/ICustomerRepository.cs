using TechAdvisorAI.Domain.Customers.Entities;
namespace TechAdvisorAI.Application.Customers.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> FindAsync(Guid id, CancellationToken ct);
    void Add(Customer customer);
}

