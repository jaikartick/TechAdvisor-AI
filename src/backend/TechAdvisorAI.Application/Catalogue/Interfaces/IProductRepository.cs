using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;

namespace TechAdvisorAI.Application.Catalogue.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<bool> ExistsBySkuAsync(Sku sku, CancellationToken cancellationToken = default);

        Task<bool> ExistsBySlugAsync(string slug, CancellationToken cancellationToken = default);

        void Add(Product product);
    }
}
