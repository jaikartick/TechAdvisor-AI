using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Catalogue.Products.Commands.ActivateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.ChangeProductPrice;
using TechAdvisorAI.Application.Catalogue.Products.Commands.DeactivateProduct;
using TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProduct;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Products;

public abstract class ProductCommandHandlerTestBase
{
    protected IProductRepository Repository { get; } =
        Substitute.For<IProductRepository>();

    protected IUnitOfWork UnitOfWork { get; } =
        Substitute.For<IUnitOfWork>();

    protected FakeTimeProvider Clock { get; } =
        new(new DateTimeOffset(
            2026, 1, 1, 10, 0, 0, TimeSpan.Zero));

    protected Product CreateProduct(bool isActive = false)
    {
        var product = new Product(
            "Samsung Galaxy S25",
            "samsung-galaxy-s25",
            "Samsung",
            new Sku("SAM-S25-256"),
            Guid.NewGuid(),
            new Money(79999m, "INR"),
            "Premium smartphone",
            Clock.GetUtcNow());

        if (isActive)
        {
            product.Activate(Clock.GetUtcNow());
        }

        Repository.GetByIdAsync(
                product.Id,
                Arg.Any<CancellationToken>())
            .Returns(product);

        return product;
    }

    protected async Task VerifySavedAsync()
    {
        await UnitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    protected async Task VerifyNotSavedAsync()
    {
        await UnitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}

public sealed class UpdateProductCommandHandlerTests
    : ProductCommandHandlerTestBase
{
    private readonly UpdateProductCommandHandler _handler;

    public UpdateProductCommandHandlerTests()
    {
        _handler = new UpdateProductCommandHandler(
            Repository,
            UnitOfWork,
            Clock);
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_UpdatesProduct()
    {
        var product = CreateProduct();

        Clock.Advance(TimeSpan.FromMinutes(30));

        var command = new UpdateProductCommand(
            product.Id,
            "Samsung Galaxy S25 Updated",
            "samsung-galaxy-s25-updated",
            "Samsung",
            "Updated description");

        Repository.ExistsBySlugAsync(
                command.Slug,
                Arg.Any<CancellationToken>())
            .Returns(false);

        var result = await _handler.HandleAsync(command);

        Assert.Equal(product.Id, result);
        Assert.Equal(command.Name, product.Name);
        Assert.Equal(command.Slug, product.Slug);
        Assert.Equal(command.Brand, product.Brand);
        Assert.Equal(command.Description, product.Description);
        Assert.Equal(Clock.GetUtcNow(), product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_DuplicateSlug_ThrowsConflictException()
    {
        var product = CreateProduct();

        var command = new UpdateProductCommand(
            product.Id,
            "Samsung Galaxy S25",
            "existing-product-slug",
            "Samsung",
            null);

        Repository.ExistsBySlugAsync(
                command.Slug,
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }

    [Fact]
    public async Task HandleAsync_UnchangedSlug_SkipsDuplicateCheck()
    {
        var product = CreateProduct();

        var command = new UpdateProductCommand(
            product.Id,
            "Updated Product Name",
            product.Slug,
            product.Brand,
            null);

        await _handler.HandleAsync(command);

        await Repository.DidNotReceive()
            .ExistsBySlugAsync(
                Arg.Any<string>(),
                Arg.Any<CancellationToken>());

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var command = new UpdateProductCommand(
            Guid.NewGuid(),
            "Updated Product",
            "updated-product",
            "Samsung",
            null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }

    [Fact]
    public async Task HandleAsync_EmptyId_ThrowsValidationException()
    {
        var command = new UpdateProductCommand(
            Guid.Empty,
            "Updated Product",
            "updated-product",
            "Samsung",
            null);

        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }
}

public sealed class ChangeProductPriceCommandHandlerTests
    : ProductCommandHandlerTestBase
{
    private readonly ChangeProductPriceCommandHandler _handler;

    public ChangeProductPriceCommandHandlerTests()
    {
        _handler = new ChangeProductPriceCommandHandler(
            Repository,
            UnitOfWork,
            Clock);
    }

    [Fact]
    public async Task HandleAsync_ValidPrice_UpdatesProductPrice()
    {
        var product = CreateProduct();

        Clock.Advance(TimeSpan.FromHours(1));

        var command = new ChangeProductPriceCommand(
            product.Id,
            74999m,
            "INR");

        var result = await _handler.HandleAsync(command);

        Assert.Equal(product.Id, result);
        Assert.Equal(74999m, product.Price.Amount);
        Assert.Equal("INR", product.Price.Currency);
        Assert.Equal(Clock.GetUtcNow(), product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_NegativePrice_ThrowsDomainException()
    {
        var product = CreateProduct();

        var command = new ChangeProductPriceCommand(
            product.Id,
            -100m,
            "INR");

        await Assert.ThrowsAsync<DomainException>(
            () => _handler.HandleAsync(command));

        Assert.Equal(79999m, product.Price.Amount);

        await VerifyNotSavedAsync();
    }

    [Theory]
    [InlineData("")]
    [InlineData("IN")]
    [InlineData("INRR")]
    [InlineData("123")]
    public async Task HandleAsync_InvalidCurrency_ThrowsDomainException(
        string currency)
    {
        var product = CreateProduct();

        var command = new ChangeProductPriceCommand(
            product.Id,
            74999m,
            currency);

        await Assert.ThrowsAsync<DomainException>(
            () => _handler.HandleAsync(command));

        Assert.Equal("INR", product.Price.Currency);

        await VerifyNotSavedAsync();
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var command = new ChangeProductPriceCommand(
            Guid.NewGuid(),
            74999m,
            "INR");

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }
}

public sealed class ActivateProductCommandHandlerTests
    : ProductCommandHandlerTestBase
{
    private readonly ActivateProductCommandHandler _handler;

    public ActivateProductCommandHandlerTests()
    {
        _handler = new ActivateProductCommandHandler(
            Repository,
            UnitOfWork,
            Clock);
    }

    [Fact]
    public async Task HandleAsync_InactiveProduct_ActivatesProduct()
    {
        var product = CreateProduct();

        Clock.Advance(TimeSpan.FromMinutes(10));

        var command = new ActivateProductCommand(product.Id);

        var result = await _handler.HandleAsync(command);

        Assert.Equal(product.Id, result);
        Assert.True(product.IsActive);
        Assert.Equal(Clock.GetUtcNow(), product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_AlreadyActive_PreservesUpdatedAt()
    {
        var product = CreateProduct(isActive: true);
        var originalUpdatedAt = product.UpdatedAt;

        Clock.Advance(TimeSpan.FromHours(1));

        await _handler.HandleAsync(
            new ActivateProductCommand(product.Id));

        Assert.True(product.IsActive);
        Assert.Equal(originalUpdatedAt, product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var command = new ActivateProductCommand(Guid.NewGuid());

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }
}

public sealed class DeactivateProductCommandHandlerTests
    : ProductCommandHandlerTestBase
{
    private readonly DeactivateProductCommandHandler _handler;

    public DeactivateProductCommandHandlerTests()
    {
        _handler = new DeactivateProductCommandHandler(
            Repository,
            UnitOfWork,
            Clock);
    }

    [Fact]
    public async Task HandleAsync_ActiveProduct_DeactivatesProduct()
    {
        var product = CreateProduct(isActive: true);

        Clock.Advance(TimeSpan.FromMinutes(10));

        var result = await _handler.HandleAsync(
            new DeactivateProductCommand(product.Id));

        Assert.Equal(product.Id, result);
        Assert.False(product.IsActive);
        Assert.Equal(Clock.GetUtcNow(), product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_AlreadyInactive_PreservesUpdatedAt()
    {
        var product = CreateProduct();
        var originalUpdatedAt = product.UpdatedAt;

        Clock.Advance(TimeSpan.FromHours(1));

        await _handler.HandleAsync(
            new DeactivateProductCommand(product.Id));

        Assert.False(product.IsActive);
        Assert.Equal(originalUpdatedAt, product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var command = new DeactivateProductCommand(Guid.NewGuid());

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }
}