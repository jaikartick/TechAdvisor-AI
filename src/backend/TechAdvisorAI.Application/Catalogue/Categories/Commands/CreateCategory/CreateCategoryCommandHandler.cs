using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;

namespace TechAdvisorAI.Application.Catalogue.Categories.Commands.CreateCategory;

public sealed class CreateCategoryCommandHandler(
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateCategoryCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        CreateCategoryCommand command,
        CancellationToken cancellationToken = default)
    {
        var category = new Category(
            command.Name,
            command.Slug,
            command.Description);

        if (await categoryRepository.ExistsBySlugAsync(
                category.Slug,
                cancellationToken))
        {
            throw new ConflictException(
                $"Category with slug '{category.Slug}' already exists.");
        }

        categoryRepository.Add(category);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return category.Id;
    }
}