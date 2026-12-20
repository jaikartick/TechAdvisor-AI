using NSubstitute;
using TechAdvisorAI.Application.Catalogue.Categories.Commands.CreateCategory;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Application.Catalogue.Categories;

public sealed class CreateCategoryCommandHandlerTests
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreateCategoryCommandHandler _handler;

    public CreateCategoryCommandHandlerTests()
    {
        _repository = Substitute.For<ICategoryRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new CreateCategoryCommandHandler(
            _repository,
            _unitOfWork);
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_CreatesCategory()
    {
        // Arrange
        var command = new CreateCategoryCommand(
            "Smartphones",
            "smartphones",
            "Mobile devices");

        _repository.ExistsBySlugAsync(
                "smartphones",
                Arg.Any<CancellationToken>())
            .Returns(false);

        // Act
        var result = await _handler.HandleAsync(command);

        // Assert
        Assert.NotEqual(Guid.Empty, result);

        _repository.Received(1).Add(
            Arg.Is<Category>(category =>
                category.Id == result &&
                category.Name == "Smartphones" &&
                category.Slug == "smartphones" &&
                category.Description == "Mobile devices"));

        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_DuplicateSlug_ThrowsConflictException()
    {
        // Arrange
        var command = new CreateCategoryCommand(
            "Smartphones",
            "smartphones",
            null);

        _repository.ExistsBySlugAsync(
                "smartphones",
                Arg.Any<CancellationToken>())
            .Returns(true);

        // Act and Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _handler.HandleAsync(command));

        _repository.DidNotReceive()
            .Add(Arg.Any<Category>());

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_UnnormalizedSlug_ChecksNormalizedSlug()
    {
        // Arrange
        var command = new CreateCategoryCommand(
            "Smartphones",
            " SMARTPHONES ",
            null);

        _repository.ExistsBySlugAsync(
                "smartphones",
                Arg.Any<CancellationToken>())
            .Returns(false);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        await _repository.Received(1)
            .ExistsBySlugAsync(
                "smartphones",
                Arg.Any<CancellationToken>());

        _repository.Received(1).Add(
            Arg.Is<Category>(category =>
                category.Slug == "smartphones"));
    }

    [Theory]
    [InlineData("", "smartphones")]
    [InlineData(" ", "smartphones")]
    [InlineData("Smartphones", "invalid slug")]
    [InlineData("Smartphones", "")]
    public async Task HandleAsync_InvalidCommand_ThrowsDomainException(
        string name,
        string slug)
    {
        // Arrange
        var command = new CreateCategoryCommand(
            name,
            slug,
            null);

        // Act and Assert
        await Assert.ThrowsAsync<DomainException>(
            () => _handler.HandleAsync(command));

        _repository.DidNotReceive()
            .Add(Arg.Any<Category>());

        await _unitOfWork.DidNotReceive()
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_PropagatesCancellationToken()
    {
        // Arrange
        using var cancellationSource =
            new CancellationTokenSource();

        var cancellationToken = cancellationSource.Token;

        var command = new CreateCategoryCommand(
            "Laptops",
            "laptops",
            null);

        _repository.ExistsBySlugAsync(
                "laptops",
                cancellationToken)
            .Returns(false);

        // Act
        await _handler.HandleAsync(
            command,
            cancellationToken);

        // Assert
        await _repository.Received(1)
            .ExistsBySlugAsync(
                "laptops",
                cancellationToken);

        await _unitOfWork.Received(1)
            .SaveChangesAsync(cancellationToken);
    }
}