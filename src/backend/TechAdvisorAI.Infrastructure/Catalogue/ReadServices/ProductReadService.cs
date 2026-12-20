using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Catalogue.Products.Models;
using TechAdvisorAI.Application.Common.Models;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Infrastructure.Persistence;

namespace TechAdvisorAI.Infrastructure.Catalogue.ReadServices;

public sealed class ProductReadService(
    TechAdvisorDbContext dbContext)
    : IProductReadService
{
    public async Task<ProductDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Where(product => product.Id == id)
            .Select(product => new
            {
                product.Id,
                product.Name,
                product.Slug,
                product.Brand,
                product.Sku,
                product.CategoryId,
                product.Price.Amount,
                product.Price.Currency,
                product.Description,
                product.IsActive,
                product.CreatedAt,
                product.UpdatedAt,

                Specifications = product.Specifications
                    .OrderBy(specification => specification.Name)
                    .Select(specification => new SpecificationDto(
                        specification.Name,
                        specification.Value))
                    .ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (product is null)
        {
            return null;
        }

        return new ProductDto(
            product.Id,
            product.Name,
            product.Slug,
            product.Brand,
            product.Sku.Value,
            product.CategoryId,
            product.Amount,
            product.Currency,
            product.Description,
            product.IsActive,
            product.Specifications,
            product.CreatedAt,
            product.UpdatedAt);
    }

    public async Task<PagedResult<ProductSummaryDto>> SearchAsync(
        ProductSearchFilter filter,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Product> query = dbContext.Products
            .AsNoTracking();

        query = ApplyFilters(query, filter);

        var totalCount = await query.CountAsync(
            cancellationToken);

        var products = await ApplySorting(query, filter)
            .Skip(pagination.Skip)
            .Take(pagination.PageSize)
            .Select(product => new
            {
                product.Id,
                product.Name,
                product.Slug,
                product.Brand,
                product.Sku,
                product.CategoryId,
                product.Price.Amount,
                product.Price.Currency,
                product.IsActive
            })
            .ToListAsync(cancellationToken);

        var items = products
            .Select(product => new ProductSummaryDto(
                product.Id,
                product.Name,
                product.Slug,
                product.Brand,
                product.Sku.Value,
                product.CategoryId,
                product.Amount,
                product.Currency,
                product.IsActive))
            .ToList();

        return new PagedResult<ProductSummaryDto>(
            items,
            totalCount,
            pagination);
    }

    private static IQueryable<Product> ApplyFilters(
        IQueryable<Product> query,
        ProductSearchFilter filter)
    {
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            query = ApplySearchTerm(
                query,
                filter.SearchTerm);
        }

        if (filter.CategoryId is Guid categoryId)
        {
            query = query.Where(product =>
                product.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            var brand = EscapeLikePattern(filter.Brand);

            query = query.Where(product =>
                EF.Functions.ILike(
                    product.Brand,
                    brand,
                    "\\"));
        }

        if (filter.MinPrice is decimal minPrice)
        {
            query = query.Where(product =>
                product.Price.Amount >= minPrice);
        }

        if (filter.MaxPrice is decimal maxPrice)
        {
            query = query.Where(product =>
                product.Price.Amount <= maxPrice);
        }

        if (!string.IsNullOrWhiteSpace(filter.Currency))
        {
            query = query.Where(product =>
                product.Price.Currency == filter.Currency);
        }

        if (filter.IsActive is bool isActive)
        {
            query = query.Where(product =>
                product.IsActive == isActive);
        }

        return query;
    }

    private static IQueryable<Product> ApplySearchTerm(
        IQueryable<Product> query,
        string searchTerm)
    {
        var pattern = $"%{EscapeLikePattern(searchTerm)}%";

        var sku = TryCreateSku(searchTerm);

        if (sku is not null)
        {
            return query.Where(product =>
                EF.Functions.ILike(
                    product.Name, pattern, "\\") ||

                EF.Functions.ILike(
                    product.Brand, pattern, "\\") ||

                product.Sku == sku);
        }

        return query.Where(product =>
            EF.Functions.ILike(
                product.Name, pattern, "\\") ||

            EF.Functions.ILike(
                product.Brand, pattern, "\\"));
    }

    private static IOrderedQueryable<Product> ApplySorting(
        IQueryable<Product> query,
        ProductSearchFilter filter)
    {
        IOrderedQueryable<Product> orderedQuery =
            (filter.SortBy, filter.SortDescending) switch
            {
                (ProductSortBy.Name, false) =>
                    query.OrderBy(product => product.Name),

                (ProductSortBy.Name, true) =>
                    query.OrderByDescending(product => product.Name),

                (ProductSortBy.Price, false) =>
                    query.OrderBy(product => product.Price.Amount),

                (ProductSortBy.Price, true) =>
                    query.OrderByDescending(product => product.Price.Amount),

                (ProductSortBy.CreatedAt, false) =>
                    query.OrderBy(product => product.CreatedAt),

                (ProductSortBy.CreatedAt, true) =>
                    query.OrderByDescending(product => product.CreatedAt),

                _ => query.OrderBy(product => product.Name)
            };

        return orderedQuery.ThenBy(product => product.Id);
    }

    private static Sku? TryCreateSku(string searchTerm)
    {
        var value = searchTerm.Trim();

        if (value.Length is 0 or > 50)
        {
            return null;
        }

        if (!value.All(character =>
                char.IsAsciiLetterOrDigit(character) ||
                character == '-' ||
                character == '_'))
        {
            return null;
        }

        return new Sku(value);
    }

    private static string EscapeLikePattern(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }
}