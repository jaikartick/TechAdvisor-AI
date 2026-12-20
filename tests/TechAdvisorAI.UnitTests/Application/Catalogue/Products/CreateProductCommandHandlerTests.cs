using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.Commands.CreateProduct;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Products;

public sealed class CreateProductCommandHandlerTests
{
    private readonly IProductRepository _productRepository =
        Substitute.For<IProductRepository>();

    private readonly ICategoryRepository _categoryRepository =
        Substitute.For<ICategoryRepository>();

    private readonly IUnitOfWork _unitOfWork =
        Substitute.For<IUnitOfWork>();

    private readonly FakeTimeProvider _timeProvider =
        new(new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero));

    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _handler = new CreateProductCommandHandler(
            _productRepository,
            _categoryRepository,
            _unitOfWork,
            _timeProvider);
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_CreatesProduct()
    {
        var command = CreateCommand();

        ConfigureValidDependencies(command);

        var result = await _handler.HandleAsync(command);

        Assert.NotEqual(Guid.Empty, result);

        _productRepository.Received(1).Add(
            Arg.Is<Product>(product =>
                product.Id == result &&
                product.Name == command.Name &&
                product.Slug == command.Slug &&
                product.Brand == command.Brand &&
                product.Sku.Value == command.Sku &&
                product.CategoryId == command.CategoryId &&
                product.Price.Amount == command.Amount &&
                product.Price.Currency == command.Currency &&
                product.Description == command.Description &&
                !product.IsActive &&
                product.CreatedAt == _timeProvider.GetUtcNow() &&
                product.UpdatedAt == product.CreatedAt));

        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_CategoryDoesNotExist_ThrowsNotFoundException()
    {
        var command = CreateCommand();

        ConfigureValidDependencies(command);

        _categoryRepository.ExistsByIdAsync(
                command.CategoryId,
                Arg.Any<CancellationToken>())
            .Returns(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await VerifyNoPersistenceAsync();
    }

    [Fact]
    public async Task HandleAsync_DuplicateSku_ThrowsConflictException()
    {
        var command = CreateCommand();

        ConfigureValidDependencies(command);

        _productRepository.ExistsBySkuAsync(
                new Sku(command.Sku),
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.HandleAsync(command));

        await VerifyNoPersistenceAsync();
    }

    [Fact]
    public async Task HandleAsync_DuplicateSlug_ThrowsConflictException()
    {
        var command = CreateCommand();

        ConfigureValidDependencies(command);

        _productRepository.ExistsBySlugAsync(
                command.Slug,
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.HandleAsync(command));

        await VerifyNoPersistenceAsync();
    }

    [Fact]
    public async Task HandleAsync_UnnormalizedSkuAndSlug_ChecksNormalizedValues()
    {
        var command = CreateCommand() with
        {
            Sku = " sam-s25-256 ",
            Slug = " SAMSUNG-GALAXY-S25 "
        };

        ConfigureValidDependencies(command);

        await _handler.HandleAsync(command);

        await _productRepository.Received(1)
            .ExistsBySkuAsync(
                new Sku("SAM-S25-256"),
                Arg.Any<CancellationToken>());

        await _productRepository.Received(1)
            .ExistsBySlugAsync(
                "samsung-galaxy-s25",
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_NegativePrice_ThrowsDomainException()
    {
        var command = CreateCommand() with
        {
            Amount = -100
        };

        ConfigureValidDependencies(command);

        await Assert.ThrowsAsync<DomainException>(
            () => _handler.HandleAsync(command));

        await VerifyNoPersistenceAsync();
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_PropagatesCancellationToken()
    {
        using var cancellationSource =
            new CancellationTokenSource();

        var token = cancellationSource.Token;
        var command = CreateCommand();

        ConfigureValidDependencies(command);

        await _handler.HandleAsync(command, token);

        await _categoryRepository.Received(1)
            .ExistsByIdAsync(command.CategoryId, token);

        await _productRepository.Received(1)
            .ExistsBySkuAsync(new Sku(command.Sku), token);

        await _productRepository.Received(1)
            .ExistsBySlugAsync(command.Slug, token);

        await _unitOfWork.Received(1)
            .SaveChangesAsync(token);
    }

    private static CreateProductCommand CreateCommand()
    {
        return new CreateProductCommand(
            "Samsung Galaxy S25",
            "samsung-galaxy-s25",
            "Samsung",
            "SAM-S25-256",
            Guid.NewGuid(),
            79999m,
            "INR",
            "Premium smartphone");
    }

    private void ConfigureValidDependencies(
        CreateProductCommand command)
    {
        _categoryRepository.ExistsByIdAsync(
                command.CategoryId,
                Arg.Any<CancellationToken>())
            .Returns(true);

        _productRepository.ExistsBySkuAsync(
                new Sku(command.Sku),
                Arg.Any<CancellationToken>())
            .Returns(false);

        _productRepository.ExistsBySlugAsync(
                command.Slug.Trim().ToLowerInvariant(),
                Arg.Any<CancellationToken>())
            .Returns(false);
    }

    private async Task VerifyNoPersistenceAsync()
    {
        _productRepository.DidNotReceive()
            .Add(Arg.Any<Product>());

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}