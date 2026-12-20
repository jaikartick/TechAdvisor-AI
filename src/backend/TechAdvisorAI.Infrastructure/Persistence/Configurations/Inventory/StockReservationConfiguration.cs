using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAdvisorAI.Domain.Inventory.Entities;
namespace TechAdvisorAI.Infrastructure.Persistence.Configurations.Inventory;


public sealed class StockReservationConfiguration : IEntityTypeConfiguration<StockReservation>
{
    public void Configure(EntityTypeBuilder<StockReservation> b)
    {
        b.ToTable("stock_reservations", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property<uint>("Version").HasColumnName("xmin").IsRowVersion();
        b.Property(x => x.ProductId).HasColumnName("product_id");
        b.Property(x => x.OrderId).HasColumnName("order_id");
        b.Property(x => x.CustomerId).HasColumnName("customer_id");
        b.Property(x => x.Quantity).HasColumnName("quantity");
        b.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.CreatedAt).HasColumnName("created_at");
        b.HasIndex(x => new { x.OrderId, x.ProductId }).IsUnique();
        b.HasIndex(x => new { x.CustomerId, x.OrderId });
        b.HasOne<StockItem>().WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.ToTable("stock_reservations", "inventory", t => t.HasCheckConstraint("ck_reservation_quantity", "quantity > 0"));
    }
}
