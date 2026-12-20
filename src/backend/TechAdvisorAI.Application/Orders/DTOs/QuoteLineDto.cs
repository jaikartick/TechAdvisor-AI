namespace TechAdvisorAI.Application.Orders.DTOs
{
    public sealed record QuoteLineDto(Guid ProductId, string Sku, string Name, int Quantity, decimal UnitPrice, string Currency);
}
