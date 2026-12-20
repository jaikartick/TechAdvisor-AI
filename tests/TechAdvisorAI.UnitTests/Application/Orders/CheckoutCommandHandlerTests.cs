using NSubstitute;
using TechAdvisorAI.Application.Cart.DTOs;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Application.Orders.Commands;
using TechAdvisorAI.Application.Orders.Interfaces;
using TechAdvisorAI.Application.Orders.Queries;

namespace TechAdvisorAI.UnitTests.Application.Ordering;

public sealed class CheckoutCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_CheckoutCommand_NotConfirmed_RejectsBeforeTransaction()
    {
        var transaction = Substitute.For<ITransactionManager>();
        var handler = Make(transaction);
        await Assert.ThrowsAsync<ValidationException>(() => handler.HandleAsync(
            new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new string('A', 64), "key", false)));
        Assert.Empty(transaction.ReceivedCalls());
    }

    [Fact]
    public async Task HandleAsync_GetCheckoutQuoteQuery_UsesAuthoritativeCataloguePrice()
    {
        var customer = Guid.NewGuid();
        var product = Guid.NewGuid();
        var cartCheckoutService = Substitute.For<ICartCheckoutService>();
        cartCheckoutService.GetAsync(customer, Arg.Any<CancellationToken>()).Returns(Task.FromResult(
            new CheckoutCartDto(Guid.NewGuid(), customer, Guid.NewGuid(), [new(product, 2)])));
        var inventoryCheckoutService = Substitute.For<IInventoryCheckoutService>();
        inventoryCheckoutService.AvailableAsync(product, Arg.Any<CancellationToken>()).Returns(Task.FromResult(3));
        var commerceCatalogueReadService = Substitute.For<ICommerceCatalogueReadService>();
        commerceCatalogueReadService.GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>()).Returns(
            Task.FromResult<IReadOnlyDictionary<Guid, CommerceProductDto>>(new Dictionary<Guid, CommerceProductDto>
            { [product] = new(product, "SKU", "Test", 12.50m, "INR", true) }));
        var customerLookup = Substitute.For<ICustomerLookupService>();
        customerLookup.EnsureCustomerExistsAsync(customer, Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        var handler = new GetCheckoutQuoteQueryHandler(inventoryCheckoutService, cartCheckoutService, commerceCatalogueReadService, customerLookup);
        var quote = await handler.HandleAsync(new GetCheckoutQuoteQuery(customer));
        Assert.Equal(25m, quote.Total);
        Assert.Equal(64, quote.Fingerprint.Length);
    }
    private static CheckoutCommandHandler Make(ITransactionManager tx) => new(Substitute.For<IOrderRepository>(), Substitute.For<ICommerceCatalogueReadService>(),
        Substitute.For<IInventoryCheckoutService>(), Substitute.For<ICartCheckoutService>(), Substitute.For<ICustomerLookupService>(), tx,
        Substitute.For<IUnitOfWork>(), TimeProvider.System);
}
