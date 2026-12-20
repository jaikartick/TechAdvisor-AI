namespace TechAdvisorAI.Application.Inventory.DTOs
{
    public sealed record StockDto(Guid ProductId, int AvailableQuantity, int ReservedQuantity);

}
