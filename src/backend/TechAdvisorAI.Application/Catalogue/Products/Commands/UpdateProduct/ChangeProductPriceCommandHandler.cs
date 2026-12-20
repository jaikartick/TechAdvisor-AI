using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;

namespace TechAdvisorAI.Application.Catalogue.Products.Commands.ChangeProductPrice;

public sealed class ChangeProductPriceCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : ICommandHandler<ChangeProductPriceCommand, Guid>
{
    public async Task<Guid> HandleAsync(
        ChangeProductPriceCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Id == Guid.Empty)
        {
            throw new ValidationException(
                "Product ID cannot be empty.");
        }

        var price = new Money(
            command.Amount,
            command.Currency);

        var product = await productRepository.GetByIdAsync(
            command.Id,
            cancellationToken)
            ?? throw new NotFoundException(
                "Product", command.Id);

        product.ChangePrice(
            price,
            timeProvider.GetUtcNow());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}