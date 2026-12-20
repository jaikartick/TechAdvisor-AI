using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Inventory.Interfaces;
using TechAdvisorAI.Domain.Inventory.Entities;

namespace TechAdvisorAI.Application.Inventory.Services
{
    public sealed class InventoryCheckoutService(IInventoryRepository inventoryRepository, TimeProvider time) : IInventoryCheckoutService
    {
        public async Task<int> AvailableAsync(Guid productId, CancellationToken ct)
            => (await inventoryRepository.FindAsync(productId, ct))?.AvailableQuantity ?? 0;

        // Only called inside Ordering's transaction. Never save independently.
        public async Task AllocateAsync(Guid orderId, Guid customerId, Guid productId, int quantity, CancellationToken ct)
        {
            var stock = await inventoryRepository.FindAsync(productId, ct);
            if (stock is null || stock.AvailableQuantity < quantity) throw new ConflictException("Insufficient stock.");
            var reservation = new StockReservation(stock, orderId, customerId, quantity, time.GetUtcNow());
            reservation.Consume(stock, orderId, customerId);
            inventoryRepository.Add(reservation);
        }
        public async Task ReturnAsync(Guid orderId, Guid customerId, IReadOnlyDictionary<Guid, int> expected, CancellationToken ct)
        {
            var reservations = await inventoryRepository.FindReservationsAsync(orderId, customerId, ct);
            if (reservations.Count != expected.Count || reservations.Any(r =>
                !expected.TryGetValue(r.ProductId, out var quantity) || quantity != r.Quantity ||
                r.Status != ReservationStatus.Consumed))
                throw new ConflictException("Reservation state does not match order.");
            foreach (var reservation in reservations.OrderBy(x => x.ProductId))
            {
                var stock = await inventoryRepository.FindAsync(reservation.ProductId, ct)
                    ?? throw new ConflictException("Stock record missing.");
                reservation.Return(stock, orderId, customerId);
            }
        }
    }
}
