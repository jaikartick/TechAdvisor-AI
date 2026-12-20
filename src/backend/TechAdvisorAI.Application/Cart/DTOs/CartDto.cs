namespace TechAdvisorAI.Application.Cart.DTOs
{
    public sealed record CartDto(Guid Id, Guid CustomerId, Guid Revision, IReadOnlyList<CartLineDto> Items);
}
