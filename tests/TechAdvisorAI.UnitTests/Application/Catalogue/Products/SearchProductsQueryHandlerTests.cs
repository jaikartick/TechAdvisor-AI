using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Catalogue.Products.Models;
using TechAdvisorAI.Application.Catalogue.Products.Queries.SearchProducts;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Products;

public sealed class SearchProductsQueryHandlerTests
{
    private readonly IProductReadService _readService =
        Substitute.For<IProductReadService>();

    private readonly SearchProductsQueryHandler _handler;

    public SearchProductsQueryHandlerTests()
    {
        _handler = new SearchProductsQueryHandler(_readService);
    }

    [Fact]
    public async Task HandleAsync_ValidQuery_ReturnsPagedProducts()
    {
        var filter = new ProductSearchFilter(
            searchTerm: "Samsung");

        var pagination = new PaginationRequest(1, 10);

        var expectedResult = new PagedResult<ProductSummaryDto>(
            new[] { CreateProductSummary() },
            totalCount: 1,
            pagination: pagination);

        _readService.SearchAsync(
                filter,
                pagination,
                Arg.Any<CancellationToken>())
            .Returns(expectedResult);

        var query = new SearchProductsQuery(
            filter,
            pagination);

        var result = await _handler.HandleAsync(query);

        Assert.Single(result.Items);
        Assert.Equal(1, result.TotalCount);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);

        Assert.Same(expectedResult, result);
    }

    [Fact]
    public async Task HandleAsync_CombinedFilters_PassesFiltersToReadService()
    {
        var categoryId = Guid.NewGuid();

        var filter = new ProductSearchFilter(
            searchTerm: "Galaxy",
            categoryId: categoryId,
            brand: "Samsung",
            minPrice: 50000m,
            maxPrice: 90000m,
            currency: "INR",
            isActive: true,
            sortBy: ProductSortBy.Price,
            sortDescending: true);

        var pagination = new PaginationRequest(2, 10);

        ConfigureEmptyResult(filter, pagination);

        await _handler.HandleAsync(
            new SearchProductsQuery(filter, pagination));

        await _readService.Received(1)
            .SearchAsync(
                Arg.Is<ProductSearchFilter>(request =>
                    request.SearchTerm == "Galaxy" &&
                    request.CategoryId == categoryId &&
                    request.Brand == "Samsung" &&
                    request.MinPrice == 50000m &&
                    request.MaxPrice == 90000m &&
                    request.Currency == "INR" &&
                    request.IsActive == true &&
                    request.SortBy == ProductSortBy.Price &&
                    request.SortDescending),
                Arg.Is<PaginationRequest>(request =>
                    request.PageNumber == 2 &&
                    request.PageSize == 10 &&
                    request.Skip == 10),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NoMatchingProducts_ReturnsEmptyResult()
    {
        var filter = new ProductSearchFilter(
            searchTerm: "Nonexistent Product");

        var pagination = new PaginationRequest(1, 20);

        ConfigureEmptyResult(filter, pagination);

        var result = await _handler.HandleAsync(
            new SearchProductsQuery(filter, pagination));

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public async Task HandleAsync_DefaultFilter_SearchesActiveProducts()
    {
        var filter = new ProductSearchFilter();

        var pagination = new PaginationRequest(1, 20);

        ConfigureEmptyResult(filter, pagination);

        await _handler.HandleAsync(
            new SearchProductsQuery(filter, pagination));

        await _readService.Received(1)
            .SearchAsync(
                Arg.Is<ProductSearchFilter>(
                    request => request.IsActive == true),
                pagination,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_IncludeAllProducts_PassesNullActiveFilter()
    {
        var filter = new ProductSearchFilter(
            isActive: null);

        var pagination = new PaginationRequest(1, 20);

        ConfigureEmptyResult(filter, pagination);

        await _handler.HandleAsync(
            new SearchProductsQuery(filter, pagination));

        await _readService.Received(1)
            .SearchAsync(
                Arg.Is<ProductSearchFilter>(
                    request => request.IsActive == null),
                pagination,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ValidQuery_PropagatesCancellationToken()
    {
        using var cancellationSource =
            new CancellationTokenSource();

        var token = cancellationSource.Token;

        var filter = new ProductSearchFilter();

        var pagination = new PaginationRequest(1, 20);

        ConfigureEmptyResult(filter, pagination);

        await _handler.HandleAsync(
            new SearchProductsQuery(filter, pagination),
            token);

        await _readService.Received(1)
            .SearchAsync(filter, pagination, token);
    }

    private void ConfigureEmptyResult(
        ProductSearchFilter filter,
        PaginationRequest pagination)
    {
        var result = new PagedResult<ProductSummaryDto>(
            Array.Empty<ProductSummaryDto>(),
            totalCount: 0,
            pagination: pagination);

        _readService.SearchAsync(
                filter,
                pagination,
                Arg.Any<CancellationToken>())
            .Returns(result);
    }

    private static ProductSummaryDto CreateProductSummary()
    {
        return new ProductSummaryDto(
            Guid.NewGuid(),
            "Samsung Galaxy S25",
            "samsung-galaxy-s25",
            "Samsung",
            "SAM-S25-256",
            Guid.NewGuid(),
            79999m,
            "INR",
            true);
    }
}