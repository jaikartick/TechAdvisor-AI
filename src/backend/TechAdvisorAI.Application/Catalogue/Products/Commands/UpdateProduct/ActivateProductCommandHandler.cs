using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.ActivateProduct;

public sealed class ActivateProductCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ICommandHandler<ActivateProductCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        ActivateProductCommand command,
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

        product.Activate(timeProvider.GetUtcNow());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}