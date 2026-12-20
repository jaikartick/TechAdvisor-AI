using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategories;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Models;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Categories;

public sealed class GetCategoriesQueryHandlerTests
{
    private readonly ICategoryReadService _readService;
    private readonly GetCategoriesQueryHandler _handler;

    public GetCategoriesQueryHandlerTests()
    {
        _readService = Substitute.For<ICategoryReadService>();

        _handler = new GetCategoriesQueryHandler(_readService);
    }

    [Fact]
    public async Task HandleAsync_ExistingCategories_ReturnsPagedResult()
    {
        // Arrange
        var pagination = new PaginationRequest(1, 2);

        var categories = new[]
        {
            new CategoryDto(
                Guid.NewGuid(),
                "Laptops",
                "laptops",
                null),

            new CategoryDto(
                Guid.NewGuid(),
                "Smartphones",
                "smartphones",
                null)
        };

        var expectedResult = new PagedResult<CategoryDto>(
            categories,
            totalCount: 5,
            pagination: pagination);

        _readService.GetCategoriesAsync(
                pagination,
                Arg.Any<CancellationToken>())
            .Returns(expectedResult);

        var query = new GetCategoriesQuery(pagination);

        // Act
        var result = await _handler.HandleAsync(query);

        // Assert
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasNextPage);
        Assert.False(result.HasPreviousPage);

        await _readService.Received(1)
            .GetCategoriesAsync(
                pagination,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NoCategories_ReturnsEmptyPagedResult()
    {
        // Arrange
        var pagination = new PaginationRequest(1, 20);

        var expectedResult = new PagedResult<CategoryDto>(
            Array.Empty<CategoryDto>(),
            totalCount: 0,
            pagination: pagination);

        _readService.GetCategoriesAsync(
                pagination,
                Arg.Any<CancellationToken>())
            .Returns(expectedResult);

        var query = new GetCategoriesQuery(pagination);

        // Act
        var result = await _handler.HandleAsync(query);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
    }

    [Fact]
    public async Task HandleAsync_SecondPage_PassesCorrectPagination()
    {
        // Arrange
        var pagination = new PaginationRequest(2, 10);

        var expectedResult = new PagedResult<CategoryDto>(
            Array.Empty<CategoryDto>(),
            totalCount: 10,
            pagination: pagination);

        _readService.GetCategoriesAsync(
                pagination,
                Arg.Any<CancellationToken>())
            .Returns(expectedResult);

        var query = new GetCategoriesQuery(pagination);

        // Act
        await _handler.HandleAsync(query);

        // Assert
        await _readService.Received(1)
            .GetCategoriesAsync(
                Arg.Is<PaginationRequest>(request =>
                    request.PageNumber == 2 &&
                    request.PageSize == 10 &&
                    request.Skip == 10),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ValidQuery_PropagatesCancellationToken()
    {
        // Arrange
        using var cancellationSource =
            new CancellationTokenSource();

        var cancellationToken = cancellationSource.Token;

        var pagination = new PaginationRequest(1, 20);

        var expectedResult = new PagedResult<CategoryDto>(
            Array.Empty<CategoryDto>(),
            totalCount: 0,
            pagination: pagination);

        _readService.GetCategoriesAsync(
                pagination,
                cancellationToken)
            .Returns(expectedResult);

        var query = new GetCategoriesQuery(pagination);

        // Act
        await _handler.HandleAsync(
            query,
            cancellationToken);

        // Assert
        await _readService.Received(1)
            .GetCategoriesAsync(
                pagination,
                cancellationToken);
    }
}