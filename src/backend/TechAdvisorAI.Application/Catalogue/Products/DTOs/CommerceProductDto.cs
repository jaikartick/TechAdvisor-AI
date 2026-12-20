namespace TechAdvisorAI.Application.Catalogue.Products.DTOs
{
    public sealed record CommerceProductDto(Guid Id, string Sku, string Name, decimal Amount, string Currency, bool IsActive);

}
