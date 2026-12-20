using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Categories.Commands.UpdateCategory;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Categories;

public sealed class UpdateCategoryCommandHandlerTests
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UpdateCategoryCommandHandler _handler;

    public UpdateCategoryCommandHandlerTests()
    {
        _repository = Substitute.For<ICategoryRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new UpdateCategoryCommandHandler(
            _repository,
            _unitOfWork);
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_UpdatesCategory()
    {
        // Arrange
        var category = CreateCategory();

        var command = new UpdateCategoryCommand(
            category.Id,
            "Mobile Phones",
            "mobile-phones",
            "Updated description");

        _repository.GetByIdAsync(
                category.Id,
                Arg.Any<CancellationToken>())
            .Returns(category);

        _repository.ExistsBySlugAsync(
                "mobile-phones",
                Arg.Any<CancellationToken>())
            .Returns(false);

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.Equal(category.Id, result);
        Assert.Equal("Mobile Phones", category.Name);
        Assert.Equal("mobile-phones", category.Slug);
        Assert.Equal("Updated description", category.Description);

        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_CategoryDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        var command = new UpdateCategoryCommand(
            Guid.NewGuid(),
            "Mobile Phones",
            "mobile-phones",
            null);

        _repository.GetByIdAsync(
                command.Id,
                Arg.Any<CancellationToken>())
            .Returns((Category?)null);

        // Act and Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.HandleAsync(command));

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_DuplicateSlug_ThrowsConflictException()
    {
        // Arrange
        var category = CreateCategory();

        var command = new UpdateCategoryCommand(
            category.Id,
            "Laptops",
            "laptops",
            null);

        _repository.GetByIdAsync(
                category.Id,
                Arg.Any<CancellationToken>())
            .Returns(category);

        _repository.ExistsBySlugAsync(
                "laptops",
                Arg.Any<CancellationToken>())
            .Returns(true);

        // Act and Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.HandleAsync(command));

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_UnchangedSlug_SkipsDuplicateCheck()
    {
        // Arrange
        var category = CreateCategory();

        var command = new UpdateCategoryCommand(
            category.Id,
            "Updated Smartphones",
            "smartphones",
            null);

        _repository.GetByIdAsync(
                category.Id,
                Arg.Any<CancellationToken>())
            .Returns(category);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        Assert.Equal("Updated Smartphones", category.Name);

        await _repository.DidNotReceive()
            .ExistsBySlugAsync(
                Arg.Any<string>(),
                Arg.Any<CancellationToken>());

        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_SameNormalizedSlug_SkipsDuplicateCheck()
    {
        // Arrange
        var category = CreateCategory();

        var command = new UpdateCategoryCommand(
            category.Id,
            "Updated Smartphones",
            " SMARTPHONES ",
            null);

        _repository.GetByIdAsync(
                category.Id,
                Arg.Any<CancellationToken>())
            .Returns(category);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        Assert.Equal("smartphones", category.Slug);

        await _repository.DidNotReceive()
            .ExistsBySlugAsync(
                Arg.Any<string>(),
                Arg.Any<CancellationToken>());

        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_EmptyId_ThrowsValidationException()
    {
        // Arrange
        var command = new UpdateCategoryCommand(
            Guid.Empty,
            "Smartphones",
            "smartphones",
            null);

        // Act and Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _handler.HandleAsync(command));

        await _repository.DidNotReceive()
            .GetByIdAsync(
                Arg.Any<Guid>(),
                Arg.Any<CancellationToken>());

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_InvalidDetails_DoesNotPersistChanges()
    {
        // Arrange
        var category = CreateCategory();

        var command = new UpdateCategoryCommand(
            category.Id,
            "Updated Name",
            "invalid slug",
            "Updated description");

        _repository.GetByIdAsync(
                category.Id,
                Arg.Any<CancellationToken>())
            .Returns(category);

        // Act and Assert
        await Assert.ThrowsAsync<DomainException>(
            () => _handler.HandleAsync(command));

        Assert.Equal("Smartphones", category.Name);
        Assert.Equal("smartphones", category.Slug);
        Assert.Equal("Mobile devices", category.Description);

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    private static Category CreateCategory()
    {
        return new Category(
            "Smartphones",
            "smartphones",
            "Mobile devices");
    }
}