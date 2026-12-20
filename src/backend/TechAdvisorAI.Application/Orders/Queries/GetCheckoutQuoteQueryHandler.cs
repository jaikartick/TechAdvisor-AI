using System.Security.Cryptography;
using System.Text.Json;
using TechAdvisorAI.Application.Cart.Interfaces;
using TechAdvisorAI.Application.Catalogue.Interfaces;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Application.Customers.Interfaces;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Application.Orders.DTOs;

namespace TechAdvisorAI.Application.Orders.Queries
{
    public sealed class GetCheckoutQuoteQueryHandler(IInventoryCheckoutService inventoryCheckoutService, 
        ICartCheckoutService cartCheckoutService, ICommerceCatalogueReadService commerceCatalogueReadService, 
        ICustomerLookupService customers)
        : IQueryHandler<GetCheckoutQuoteQuery, CheckoutQuoteDto>
    {
        public Task<CheckoutQuoteDto> HandleAsync(GetCheckoutQuoteQuery query, CancellationToken cancellationToken = default)
            => QuoteAsync(query.CustomerId, cancellationToken);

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
    }

}
