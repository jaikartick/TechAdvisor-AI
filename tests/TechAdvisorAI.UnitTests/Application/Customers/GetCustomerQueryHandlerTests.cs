using NSubstitute;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Application.Customers.Queries;
using TechAdvisorAI.Domain.Customers.Entities;

namespace TechAdvisorAI.UnitTests.Application.Customers;

public sealed class GetCustomerQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_GetCustomerQuery_UnknownCustomer_ThrowsNotFound()
    {
        var customerRepository = Substitute.For<ICustomerRepository>();
        customerRepository.FindAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult<Customer?>(null));
        var handler = new GetCustomerQueryHandler(customerRepository);
        await Assert.ThrowsAsync<NotFoundException>(() => handler.HandleAsync(new GetCustomerQuery(Guid.NewGuid())));
    }
}
