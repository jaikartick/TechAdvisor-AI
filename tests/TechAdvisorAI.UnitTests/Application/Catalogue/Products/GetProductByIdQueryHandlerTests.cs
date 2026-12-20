using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.DTOs;
using TechAdvisorAI.Application.Catalogue.Products.Queries.GetProductById;
using TechAdvisorAI.Application.Common.Exceptions;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Products;

public sealed class GetProductByIdQueryHandlerTests
{
    private readonly IProductReadService _readService =
        Substitute.For<IProductReadService>();

    private readonly GetProductByIdQueryHandler _handler;

    public GetProductByIdQueryHandlerTests()
    {
        _handler = new GetProductByIdQueryHandler(_readService);
    }

    [Fact]
    public async Task HandleAsync_ActiveProduct_ReturnsProductDto()
    {
        var product = CreateProductDto(isActive: true);

        ConfigureProduct(product);

        var query = new GetProductByIdQuery(product.Id);

        var result = await _handler.HandleAsync(query);

        Assert.Equal(product, result);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task HandleAsync_InactiveProduct_ThrowsNotFoundException()
    {
        var product = CreateProductDto(isActive: false);

        ConfigureProduct(product);

        var query = new GetProductByIdQuery(
            product.Id,
            IncludeInactive: false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(query));
    }

    [Fact]
    public async Task HandleAsync_IncludeInactive_ReturnsInactiveProduct()
    {
        var product = CreateProductDto(isActive: false);

        ConfigureProduct(product);

        var query = new GetProductByIdQuery(
            product.Id,
            IncludeInactive: true);

        var result = await _handler.HandleAsync(query);

        Assert.Equal(product, result);
        Assert.False(result.IsActive);
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var productId = Guid.NewGuid();

        _readService.GetByIdAsync(
                productId,
                Arg.Any<CancellationToken>())
            .Returns((ProductDto?)null);

        var query = new GetProductByIdQuery(productId);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(query));
    }

    [Fact]
    public async Task HandleAsync_EmptyId_ThrowsValidationException()
    {
        var query = new GetProductByIdQuery(Guid.Empty);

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
        using var cancellationSource =
            new CancellationTokenSource();

        var token = cancellationSource.Token;

        var product = CreateProductDto(isActive: true);

        ConfigureProduct(product);

        await _handler.HandleAsync(
            new GetProductByIdQuery(product.Id),
            token);

        await _readService.Received(1)
            .GetByIdAsync(product.Id, token);
    }

    private void ConfigureProduct(ProductDto product)
    {
        _readService.GetByIdAsync(
                product.Id,
                Arg.Any<CancellationToken>())
            .Returns(product);
    }

    private static ProductDto CreateProductDto(bool isActive)
    {
        var timestamp = new DateTimeOffset(
            2026, 1, 1, 10, 0, 0, TimeSpan.Zero);

        return new ProductDto(
            Guid.NewGuid(),
            "Samsung Galaxy S25",
            "samsung-galaxy-s25",
            "Samsung",
            "SAM-S25-256",
            Guid.NewGuid(),
            79999m,
            "INR",
            "Premium smartphone",
            isActive,
            new[]
            {
                new SpecificationDto("RAM", "12 GB"),
                new SpecificationDto("Storage", "256 GB")
            },
            timestamp,
            timestamp);
    }
}