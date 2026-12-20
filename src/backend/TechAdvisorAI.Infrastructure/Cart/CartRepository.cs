using Microsoft.EntityFrameworkCore;
using TechAdvisorAI.Application.Cart.Interfaces;
using CartAggregate = TechAdvisorAI.Domain.Cart.Entities.Cart;
using TechAdvisorAI.Infrastructure.Persistence;
namespace TechAdvisorAI.Infrastructure.Cart;


public sealed class CartRepository(TechAdvisorDbContext db) : ICartRepository
{
    public Task<CartAggregate?> FindByCustomerAsync(Guid customerId, CancellationToken ct) =>
        db.Set<CartAggregate>().Include(x => x.Items).SingleOrDefaultAsync(x => x.CustomerId == customerId, ct);
    public void Add(CartAggregate cart) => db.Set<CartAggregate>().Add(cart);
}
