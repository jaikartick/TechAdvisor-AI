namespace TechAdvisorAI.Application.Orders.DTOs
{
    public sealed record CheckoutQuoteDto(Guid CartId, Guid Revision, string Fingerprint, decimal Total, string Currency, IReadOnlyList<QuoteLineDto> Items);

}
