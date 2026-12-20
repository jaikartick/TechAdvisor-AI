using NSubstitute;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.Interfaces;
using CartAggregate = TechAdvisorAI.Domain.Cart.Entities.Cart;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Cart.Commands;

namespace TechAdvisorAI.UnitTests.Application.Cart;

public sealed class SetCartItemCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_SetCartItemCommand_StaleRevision_DoesNotSave()
    {
        var owner = Guid.NewGuid();
        var product = Guid.NewGuid();
        var cartRepository = Substitute.For<ICartRepository>();
        cartRepository.FindByCustomerAsync(owner, Arg.Any<CancellationToken>()).Returns(Task.FromResult<CartAggregate?>(
            new CartAggregate(owner, DateTimeOffset.UtcNow)));
        var customerLookup = Substitute.For<ICustomerLookupService>();
        customerLookup.EnsureCustomerExistsAsync(owner, Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        var commerceCatalogueReadService = Substitute.For<ICommerceCatalogueReadService>();
        commerceCatalogueReadService.GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>()).Returns(
            Task.FromResult<IReadOnlyDictionary<Guid, CommerceProductDto>>(new Dictionary<Guid, CommerceProductDto>
            { [product] = new(product, "SKU", "Test", 10, "INR", true) }));
        var uow = Substitute.For<IUnitOfWork>();
        var handler = new SetCartItemCommandHandler(cartRepository, customerLookup, commerceCatalogueReadService, uow, TimeProvider.System);
        await Assert.ThrowsAsync<ConflictException>(() => handler.HandleAsync(new SetCartItemCommand(owner, product, 1, Guid.NewGuid())));
        await uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
