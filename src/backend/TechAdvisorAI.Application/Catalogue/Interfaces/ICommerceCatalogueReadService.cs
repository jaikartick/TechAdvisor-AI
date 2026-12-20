using TechAdvisorAI.Application.Catalogue.Products.DTOs;

namespace TechAdvisorAI.Application.Catalogue.Interfaces
{
    public interface ICommerceCatalogueReadService
    {
        Task<IReadOnlyDictionary<Guid, CommerceProductDto>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct);
    }
}
