using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Inventory.Commands;
using TechAdvisorAI.Application.Inventory.Interfaces;

namespace TechAdvisorAI.UnitTests.Application.Inventory;

public sealed class ReceiveStockCommandHandlerTests
{
    [Fact]
    public async Task HandleAsync_ReceiveStockCommand_InvalidQuantity_DoesNotSave()
    {
        var uow = Substitute.For<IUnitOfWork>();
        var handler = new ReceiveStockCommandHandler(Substitute.For<IInventoryRepository>(),
            Substitute.For<ICommerceCatalogueReadService>(), uow);
        await Assert.ThrowsAsync<ValidationException>(() => handler.HandleAsync(new ReceiveStockCommand(Guid.NewGuid(), 0)));
        await uow.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
