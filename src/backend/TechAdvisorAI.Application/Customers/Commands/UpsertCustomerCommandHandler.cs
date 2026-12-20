using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.DTOs;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Domain.Customers.Entities;

namespace TechAdvisorAI.Application.Customers.Commands
{
    public sealed class UpsertCustomerCommandHandler(ICustomerRepository repository, IUnitOfWork uow, TimeProvider time)
    : ICommandHandler<UpsertCustomerCommand, CustomerDto>
    {
        public async Task<CustomerDto> HandleAsync(UpsertCustomerCommand command, CancellationToken cancellationToken = default)
        {
            var customer = await repository.FindAsync(command.CustomerId, cancellationToken);
            if (customer is null)
            {
                customer = new Customer(command.CustomerId, command.DisplayName, time.GetUtcNow());
                repository.Add(customer);
            }
            else customer.ChangeName(command.DisplayName, time.GetUtcNow());
            await uow.SaveChangesAsync(cancellationToken);
            return Map(customer);
        }

        private static CustomerDto Map(Customer c) => new(c.Id, c.DisplayName, c.CreatedAt, c.UpdatedAt);
    }
}
