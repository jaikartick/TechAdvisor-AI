using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Inventory.DTOs;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Domain.Inventory.Entities;

namespace TechAdvisorAI.Application.Inventory.Queries
{
    internal class GetStockQueryHandler(IInventoryRepository repository, ICommerceCatalogueReadService commerceCatalogueReadService) 
        : IQueryHandler<GetStockQuery, StockDto>
    {
        public async Task<StockDto> HandleAsync(GetStockQuery query, CancellationToken cancellationToken = default)
        {
            var products = await commerceCatalogueReadService.GetByIdsAsync([query.ProductId], cancellationToken);
            if (!products.ContainsKey(query.ProductId)) throw new NotFoundException("Product not found.");
            var stock = await repository.FindAsync(query.ProductId, cancellationToken);
            return stock is null ? new(query.ProductId, 0, 0) : Map(stock);
        }

        private static StockDto Map(StockItem stock) => new(stock.ProductId, stock.AvailableQuantity, stock.ReservedQuantity);
    }
}
