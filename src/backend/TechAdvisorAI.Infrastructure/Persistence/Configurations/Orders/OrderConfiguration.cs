using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAdvisorAI.Domain.Orders.Entities;
namespace TechAdvisorAI.Infrastructure.Persistence.Configurations.Ordering;


public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("orders", "ordering");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property<uint>("Version").HasColumnName("xmin").IsRowVersion();
        b.Property(x => x.CustomerId).HasColumnName("customer_id");
        b.Property(x => x.CartId).HasColumnName("cart_id");
        b.Property(x => x.IdempotencyKey).HasColumnName("idempotency_key").HasMaxLength(100).IsRequired();
        b.Property(x => x.RequestHash).HasColumnName("request_hash").HasMaxLength(64).IsRequired();
        b.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        b.Property(x => x.Total).HasColumnName("total").HasPrecision(18, 2);
        b.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.CreatedAt).HasColumnName("created_at");
        b.Property(x => x.CancelledAt).HasColumnName("cancelled_at");
        b.HasIndex(x => new { x.CustomerId, x.IdempotencyKey }).IsUnique();
        b.HasIndex(x => new { x.CustomerId, x.CreatedAt });
        b.ToTable("orders", "ordering", t => t.HasCheckConstraint("ck_order_total", "total >= 0"));
        b.OwnsMany(x => x.Items, item =>
        {
            item.ToTable("order_items", "ordering", t =>
            {
                t.HasCheckConstraint("ck_order_item_quantity", "quantity > 0");
                t.HasCheckConstraint("ck_order_item_price", "unit_price >= 0");
            });
            item.WithOwner().HasForeignKey("OrderId");
            item.Property<Guid>("OrderId").HasColumnName("order_id");
            item.Property(x => x.ProductId).HasColumnName("product_id").ValueGeneratedNever();
            item.HasKey("OrderId", nameof(OrderItem.ProductId));
            item.Property(x => x.Sku).HasColumnName("sku").HasMaxLength(50).IsRequired();
            item.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
            item.Property(x => x.Quantity).HasColumnName("quantity");
            item.Property(x => x.UnitPrice).HasColumnName("unit_price").HasPrecision(18, 2);
            item.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        });
        b.Navigation(x => x.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
