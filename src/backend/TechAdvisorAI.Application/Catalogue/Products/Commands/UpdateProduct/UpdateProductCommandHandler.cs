using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ICommandHandler<UpdateProductCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        UpdateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Id == Guid.Empty)
        {
            throw new ValidationException(
                "Product ID cannot be empty.");
        }

        var product = await productRepository.GetByIdAsync(
            command.Id,
            cancellationToken)
            ?? throw new NotFoundException(
                "Product", command.Id);

        var originalSlug = product.Slug;

        product.UpdateDetails(
            command.Name,
            command.Slug,
            command.Brand,
            command.Description,
            timeProvider.GetUtcNow());

        if (!string.Equals(
                originalSlug,
                product.Slug,
                StringComparison.Ordinal))
        {
            if (await productRepository.ExistsBySlugAsync(
                    product.Slug,
                    cancellationToken))
            {
                throw new ConflictException(
                    $"Product with slug '{product.Slug}' already exists.");
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}