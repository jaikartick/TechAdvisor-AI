using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Categories.Commands.UpdateCategory;

public sealed class UpdateCategoryCommandHandler(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateCategoryCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        UpdateCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Id == Guid.Empty)
        {
            throw new ValidationException(
                "Category ID cannot be empty.");
        }

        var category = await categoryRepository.GetByIdAsync(
            command.Id,
            cancellationToken)
            ?? throw new NotFoundException(
                "Category", command.Id);

        var originalSlug = category.Slug;

        category.UpdateDetails(
            command.Name,
            command.Slug,
            command.Description);

        if (!string.Equals(
                originalSlug,
                category.Slug,
                StringComparison.Ordinal))
        {
            if (await categoryRepository.ExistsBySlugAsync(
                    category.Slug,
                    cancellationToken))
            {
                throw new ConflictException(
                    $"Category with slug '{category.Slug}' already exists.");
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
}