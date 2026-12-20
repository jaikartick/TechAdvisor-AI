using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Categories.DTOs;
using TechAdvisorAI.Application.Catalogue.Categories.Queries.GetCategoryById;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Categories;

public sealed class GetCategoryByIdQueryHandlerTests
{
    private readonly ICategoryReadService _readService;
    private readonly GetCategoryByIdQueryHandler _handler;

    public GetCategoryByIdQueryHandlerTests()
    {
        _readService = Substitute.For<ICategoryReadService>();

        _handler = new GetCategoryByIdQueryHandler(_readService);
    }

    [Fact]
    public async Task HandleAsync_ExistingCategory_ReturnsCategoryDto()
    {
        // Arrange
        var category = new CategoryDto(
            Guid.NewGuid(),
            "Smartphones",
            "smartphones",
            "Mobile devices");

        _readService.GetByIdAsync(
                category.Id,
                Arg.Any<CancellationToken>())
            .Returns(category);

        var query = new GetCategoryByIdQuery(category.Id);

        // Act
        var result = await _handler.HandleAsync(query);

        // Assert
        Assert.Equal(category, result);

        await _readService.Received(1)
            .GetByIdAsync(
                category.Id,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NonexistentCategory_ThrowsNotFoundException()
    {
        // Arrange
        var categoryId = Guid.NewGuid();

        _readService.GetByIdAsync(
                categoryId,
                Arg.Any<CancellationToken>())
            .Returns((CategoryDto?)null);

        var query = new GetCategoryByIdQuery(categoryId);

        // Act and Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(query));
    }

    [Fact]
    public async Task HandleAsync_EmptyId_ThrowsValidationException()
    {
        // Arrange
        var query = new GetCategoryByIdQuery(Guid.Empty);

        // Act and Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.HandleAsync(query));

        await _readService.DidNotReceive()
            .GetByIdAsync(
                Arg.Any<Guid>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ValidQuery_PropagatesCancellationToken()
    {
        // Arrange
        using var cancellationSource =
            new CancellationTokenSource();

        var cancellationToken = cancellationSource.Token;

        var category = new CategoryDto(
            Guid.NewGuid(),
            "Laptops",
            "laptops",
            null);

        _readService.GetByIdAsync(
                category.Id,
                cancellationToken)
            .Returns(category);

        var query = new GetCategoryByIdQuery(category.Id);

        // Act
        await _handler.HandleAsync(query, cancellationToken);

        // Assert
        await _readService.Received(1)
            .GetByIdAsync(
                category.Id,
                cancellationToken);
    }
}