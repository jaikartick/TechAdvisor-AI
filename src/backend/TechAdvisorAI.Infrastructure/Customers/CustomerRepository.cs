using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Domain.Customers.Entities;
using TechAdvisorAI.Infrastructure.Persistence;
namespace TechAdvisorAI.Infrastructure.Customers;


public sealed class CustomerRepository(TechAdvisorDbContext db) : ICustomerRepository
{
    public Task<Customer?> FindAsync(Guid id, CancellationToken ct) =>
        db.Set<Customer>().SingleOrDefaultAsync(x => x.Id == id, ct);
    public void Add(Customer customer) => db.Set<Customer>().Add(customer);
}
