using TechAdvisorAI.Application.Catalogue.Products.Commands.AddProductSpecification;
using TechAdvisorAI.Application.Catalogue.Products.Commands.RemoveProductSpecification;
using TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProductSpecification;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Products;

public sealed class AddProductSpecificationCommandHandlerTests
    : ProductCommandHandlerTestBase
{
    private readonly AddProductSpecificationCommandHandler _handler;

    public AddProductSpecificationCommandHandlerTests()
    {
        _handler = new AddProductSpecificationCommandHandler(
            Repository,
            UnitOfWork,
            Clock);
    }

    [Fact]
    public async Task HandleAsync_ValidSpecification_AddsSpecification()
    {
        var product = CreateProduct();

        Clock.Advance(TimeSpan.FromMinutes(10));

        var command = new AddProductSpecificationCommand(
            product.Id,
            "RAM",
            "12 GB");

        var result = await _handler.HandleAsync(command);

        Assert.Equal(product.Id, result);

        var specification = Assert.Single(product.Specifications);

        Assert.Equal("RAM", specification.Name);
        Assert.Equal("12 GB", specification.Value);
        Assert.Equal(Clock.GetUtcNow(), product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_DuplicateName_ThrowsDomainException()
    {
        var product = CreateProduct();

        product.AddSpecification(
            new Specification("RAM", "12 GB"),
            Clock.GetUtcNow());

        var command = new AddProductSpecificationCommand(
            product.Id,
            "ram",
            "16 GB");

        await Assert.ThrowsAsync<DomainException>(
            () => _handler.HandleAsync(command));

        var specification = Assert.Single(product.Specifications);

        Assert.Equal("12 GB", specification.Value);

        await VerifyNotSavedAsync();
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var command = new AddProductSpecificationCommand(
            Guid.NewGuid(),
            "RAM",
            "12 GB");

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }
}

public sealed class UpdateProductSpecificationCommandHandlerTests
    : ProductCommandHandlerTestBase
{
    private readonly UpdateProductSpecificationCommandHandler _handler;

    public UpdateProductSpecificationCommandHandlerTests()
    {
        _handler = new UpdateProductSpecificationCommandHandler(
            Repository,
            UnitOfWork,
            Clock);
    }

    [Fact]
    public async Task HandleAsync_ExistingSpecification_UpdatesValue()
    {
        var product = CreateProduct();

        product.AddSpecification(
            new Specification("RAM", "12 GB"),
            Clock.GetUtcNow());

        Clock.Advance(TimeSpan.FromMinutes(15));

        var command = new UpdateProductSpecificationCommand(
            product.Id,
            "RAM",
            "16 GB");

        var result = await _handler.HandleAsync(command);

        Assert.Equal(product.Id, result);

        var specification = Assert.Single(product.Specifications);

        Assert.Equal("RAM", specification.Name);
        Assert.Equal("16 GB", specification.Value);
        Assert.Equal(Clock.GetUtcNow(), product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_DifferentNameCasing_UpdatesSpecification()
    {
        var product = CreateProduct();

        product.AddSpecification(
            new Specification("RAM", "12 GB"),
            Clock.GetUtcNow());

        var command = new UpdateProductSpecificationCommand(
            product.Id,
            "ram",
            "16 GB");

        await _handler.HandleAsync(command);

        var specification = Assert.Single(product.Specifications);

        Assert.Equal("RAM", specification.Name);
        Assert.Equal("16 GB", specification.Value);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_SpecificationNotFound_ThrowsDomainException()
    {
        var product = CreateProduct();

        var command = new UpdateProductSpecificationCommand(
            product.Id,
            "RAM",
            "16 GB");

        await Assert.ThrowsAsync<DomainException>(
            () => _handler.HandleAsync(command));

        Assert.Empty(product.Specifications);

        await VerifyNotSavedAsync();
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var command = new UpdateProductSpecificationCommand(
            Guid.NewGuid(),
            "RAM",
            "16 GB");

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }
}

public sealed class RemoveProductSpecificationCommandHandlerTests
    : ProductCommandHandlerTestBase
{
    private readonly RemoveProductSpecificationCommandHandler _handler;

    public RemoveProductSpecificationCommandHandlerTests()
    {
        _handler = new RemoveProductSpecificationCommandHandler(
            Repository,
            UnitOfWork,
            Clock);
    }

    [Fact]
    public async Task HandleAsync_ExistingSpecification_RemovesSpecification()
    {
        var product = CreateProduct();

        product.AddSpecification(
            new Specification("RAM", "12 GB"),
            Clock.GetUtcNow());

        product.AddSpecification(
            new Specification("Storage", "256 GB"),
            Clock.GetUtcNow());

        Clock.Advance(TimeSpan.FromMinutes(15));

        var command = new RemoveProductSpecificationCommand(
            product.Id,
            "RAM");

        var result = await _handler.HandleAsync(command);

        Assert.Equal(product.Id, result);

        var remainingSpecification =
            Assert.Single(product.Specifications);

        Assert.Equal("Storage", remainingSpecification.Name);
        Assert.Equal(Clock.GetUtcNow(), product.UpdatedAt);

        await VerifySavedAsync();
    }

    [Fact]
    public async Task HandleAsync_SpecificationNotFound_ThrowsDomainException()
    {
        var product = CreateProduct();

        var command = new RemoveProductSpecificationCommand(
            product.Id,
            "RAM");

        await Assert.ThrowsAsync<DomainException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ThrowsNotFoundException()
    {
        var command = new RemoveProductSpecificationCommand(
            Guid.NewGuid(),
            "RAM");

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await VerifyNotSavedAsync();
    }
}