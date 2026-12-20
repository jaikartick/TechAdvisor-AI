using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(
    Guid Id,
    bool IncludeInactive = false) : IQuery<ProductDto>;