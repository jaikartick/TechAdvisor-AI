namespace TechAdvisorAI.Application.Cart.DTOs
{
    public sealed record CheckoutCartDto(Guid Id, Guid CustomerId, Guid Revision, IReadOnlyList<CheckoutCartLineDto> Items);

}
