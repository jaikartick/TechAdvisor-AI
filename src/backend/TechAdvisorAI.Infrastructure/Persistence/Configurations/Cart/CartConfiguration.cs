using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAdvisorAI.Domain.Cart.Entities;
using CartAggregate = TechAdvisorAI.Domain.Cart.Entities.Cart;
namespace TechAdvisorAI.Infrastructure.Persistence.Configurations.Cart;


public sealed class CartConfiguration : IEntityTypeConfiguration<CartAggregate>
{
    public void Configure(EntityTypeBuilder<CartAggregate> b)
    {
        b.ToTable("carts", "cart");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property<uint>("Version").HasColumnName("xmin").IsRowVersion();
        b.Property(x => x.CustomerId).HasColumnName("customer_id");
        b.Property(x => x.Revision).HasColumnName("revision");
        b.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        b.HasIndex(x => x.CustomerId).IsUnique();
        b.OwnsMany(x => x.Items, item =>
        {
            item.ToTable("cart_items", "cart", t => t.HasCheckConstraint("ck_cart_quantity", "quantity BETWEEN 1 AND 999"));
            item.WithOwner().HasForeignKey("CartId");
            item.Property<Guid>("CartId").HasColumnName("cart_id");
            item.Property(x => x.ProductId).HasColumnName("product_id").ValueGeneratedNever();
            item.HasKey("CartId", nameof(CartItem.ProductId));
            item.Property(x => x.Quantity).HasColumnName("quantity");
        });
        b.Navigation(x => x.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
