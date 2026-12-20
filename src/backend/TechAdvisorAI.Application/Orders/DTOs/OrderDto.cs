namespace TechAdvisorAI.Application.Orders.DTOs
{
    public sealed record OrderDto(Guid Id, Guid CartId, string Status, decimal Total, string Currency,
            DateTimeOffset CreatedAt, DateTimeOffset? CancelledAt, IReadOnlyList<QuoteLineDto> Items);
}
