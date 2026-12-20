using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Inventory.DTOs;

namespace TechAdvisorAI.Application.Inventory.Queries
{
    public sealed record GetStockQuery(Guid ProductId) : IQuery<StockDto>;
}
