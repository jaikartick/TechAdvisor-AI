using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Inventory.DTOs;

namespace TechAdvisorAI.Application.Inventory.Commands
{
    public sealed record ReceiveStockCommand(Guid ProductId, int Quantity) : ICommand<StockDto>;
}
