using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ICommandHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        var product = new Product(
            name: command.Name,
            slug: command.Slug,
            brand: command.Brand,
            sku: new Sku(command.Sku),
            categoryId: command.CategoryId,
            price: new Money(command.Amount, command.Currency),
            description: command.Description,
            createdAt: timeProvider.GetUtcNow());

        if (!await categoryRepository.ExistsByIdAsync(
                product.CategoryId,
                cancellationToken))
        {
            throw new NotFoundException(
                "Category", product.CategoryId);
        }

        if (await productRepository.ExistsBySkuAsync(
                product.Sku,
                cancellationToken))
        {
            throw new ConflictException(
                $"Product with SKU '{product.Sku.Value}' already exists.");
        }

        if (await productRepository.ExistsBySlugAsync(
                product.Slug,
                cancellationToken))
        {
            throw new ConflictException(
                $"Product with slug '{product.Slug}' already exists.");
        }

        productRepository.Add(product);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}