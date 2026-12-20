namespace TechAdvisorAI.Application.Cart.DTOs
{
    public sealed record CheckoutCartLineDto(Guid ProductId, int Quantity);

}
