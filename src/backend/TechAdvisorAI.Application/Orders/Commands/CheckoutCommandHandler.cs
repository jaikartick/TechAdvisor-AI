using System.Security.Cryptography;
using System.Text.Json;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;
using TechAdvisorAI.Application.Orders.Interfaces;
using TechAdvisorAI.Domain.Orders.Entities;

namespace TechAdvisorAI.Application.Orders.Commands
{
    public sealed class CheckoutCommandHandler(IOrderRepository orderRepository, ICommerceCatalogueReadService commerceCatalogueReadService, 
        IInventoryCheckoutService inventoryCheckoutService, ICartCheckoutService cartCheckoutService, 
        ICustomerLookupService customers, ITransactionManager transaction, IUnitOfWork uow, TimeProvider time) 
        : ICommandHandler<CheckoutCommand, OrderDto>
    {
        public Task<OrderDto> HandleAsync(CheckoutCommand command, CancellationToken cancellationToken = default)
        {
            if (!command.Confirmed || command.CartId == Guid.Empty || command.Revision == Guid.Empty ||
                command.Fingerprint is not { Length: 64 } || command.Fingerprint.Any(c => !Uri.IsHexDigit(c)) ||
                string.IsNullOrWhiteSpace(command.IdempotencyKey) || command.IdempotencyKey.Trim().Length > 100)
                throw new ValidationException("Confirmed checkout, cart revision, quote fingerprint and idempotency key required.");
            var key = command.IdempotencyKey.Trim();
            var fingerprint = command.Fingerprint.ToUpperInvariant();
            var requestHash = Hash(new { command.CartId, command.Revision, Fingerprint = fingerprint });
            return transaction.ExecuteAsync((Func<CancellationToken, Task<OrderDto>>)(async ct =>
            {
                await customers.EnsureCustomerExistsAsync(command.CustomerId, ct);
                var existing = await orderRepository.FindByKeyAsync(command.CustomerId, key, ct);
                if (existing is not null)
                {
                    if (existing.RequestHash != requestHash) throw new ConflictException("Idempotency key reused for a different checkout.");
                    return Map(existing);
                }
                var quote = await QuoteAsync(command.CustomerId, ct);
                if (quote.CartId != command.CartId || quote.Revision != command.Revision || quote.Fingerprint != fingerprint)
                    throw new ConflictException("Cart or prices changed. Request a fresh quote and confirm again.");
                var order = new Order(command.CustomerId, quote.CartId, key, requestHash,
                    quote.Items.Select(x => new OrderItem(x.ProductId, x.Sku, x.Name, x.Quantity, x.UnitPrice, x.Currency)),
                    time.GetUtcNow());
                foreach (var line in quote.Items.OrderBy(x => x.ProductId))
                    await inventoryCheckoutService.AllocateAsync(order.Id, command.CustomerId, line.ProductId, line.Quantity, ct);
                orderRepository.Add(order);
                await cartCheckoutService.ClearAsync(command.CustomerId, command.Revision, ct);
                await uow.SaveChangesAsync(ct);
                return Map(order);
            }), cancellationToken);
        }

        private async Task<CheckoutQuoteDto> QuoteAsync(Guid customerId, CancellationToken ct)
        {
            await customers.EnsureCustomerExistsAsync(customerId, ct);
            var cart = await cartCheckoutService.GetAsync(customerId, ct);
            if (cart.Items.Count == 0) throw new ConflictException("Cart is empty.");
            var products = await commerceCatalogueReadService.GetByIdsAsync(cart.Items.Select(x => x.ProductId), ct);
            var lines = new List<QuoteLineDto>();
            foreach (var item in cart.Items.OrderBy(x => x.ProductId))
            {
                if (!products.TryGetValue(item.ProductId, out var product) || !product.IsActive)
                    throw new ConflictException("A cart product is no longer available.");
                if (await inventoryCheckoutService.AvailableAsync(item.ProductId, ct) < item.Quantity)
                    throw new ConflictException("Insufficient stock.");
                lines.Add(new(item.ProductId, product.Sku, product.Name, item.Quantity, product.Amount, product.Currency));
            }
            var currency = lines[0].Currency;
            if (lines.Any(x => x.Currency != currency)) throw new ConflictException("Mixed currencies are not supported.");
            var total = lines.Sum(x => x.UnitPrice * x.Quantity);
            // Fingerprint is deterministic over the authoritative, ordered snapshot.
            var fingerprint = Hash(new { cart.CustomerId, cart.Id, cart.Revision, Lines = lines });
            return new(cart.Id, cart.Revision, fingerprint, total, currency, lines);
        }

        private static string Hash<T>(T payload) => Convert.ToHexString(
            SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(payload)));

        private static OrderDto Map(Order order) => new(order.Id, order.CartId, order.Status.ToString(), order.Total,
            order.Currency, order.CreatedAt, order.CancelledAt, order.Items.OrderBy(x => x.ProductId)
                .Select(x => new QuoteLineDto(x.ProductId, x.Sku, x.Name, x.Quantity, x.UnitPrice, x.Currency)).ToArray());
    }
}
