using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.AddProductSpecification;

public sealed class AddProductSpecificationCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ICommandHandler<AddProductSpecificationCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        AddProductSpecificationCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Id == Guid.Empty)
        {
            throw new ValidationException(
                "Product ID cannot be empty.");
        }

        var specification = new Specification(
            command.Name,
            command.Value);

        var product = await productRepository.GetByIdAsync(
            command.Id,
            cancellationToken)
            ?? throw new NotFoundException(
                "Product", command.Id);

        product.AddSpecification(
            specification,
            timeProvider.GetUtcNow());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}