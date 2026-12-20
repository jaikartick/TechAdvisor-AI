using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Inventory.DTOs;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Domain.Inventory.Entities;

namespace TechAdvisorAI.Application.Inventory.Commands
{
    public sealed class ReceiveStockCommandHandler(IInventoryRepository repository, ICommerceCatalogueReadService commerceCatalogueReadService, IUnitOfWork uow)
        : ICommandHandler<ReceiveStockCommand, StockDto>
    {
        public async Task<StockDto> HandleAsync(ReceiveStockCommand command, CancellationToken cancellationToken = default)
        {
            if (command.Quantity <= 0) throw new ValidationException("Quantity must be positive.");
            var products = await commerceCatalogueReadService.GetByIdsAsync([command.ProductId], cancellationToken);
            if (!products.ContainsKey(command.ProductId)) throw new NotFoundException("Product not found.");
            var stock = await repository.FindAsync(command.ProductId, cancellationToken);
            if (stock is null)
            {
                stock = new StockItem(command.ProductId, command.Quantity);
                repository.Add(stock);
            }
            else stock.Receive(command.Quantity);
            await uow.SaveChangesAsync(cancellationToken);
            return Map(stock);
        }

        private static StockDto Map(StockItem stock) => new(stock.ProductId, stock.AvailableQuantity, stock.ReservedQuantity);
    }

}
