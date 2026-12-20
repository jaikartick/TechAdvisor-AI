using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAdvisorAI.Domain.Inventory.Entities;
namespace TechAdvisorAI.Infrastructure.Persistence.Configurations.Inventory;


public sealed class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> b)
    {
        b.ToTable("stock_items", "inventory");
        b.HasKey(x => x.ProductId);
        b.Property(x => x.ProductId).HasColumnName("product_id").ValueGeneratedNever();
        b.Property<uint>("Version").HasColumnName("xmin").IsRowVersion();
        b.Property(x => x.AvailableQuantity).HasColumnName("available_quantity");
        b.Property(x => x.ReservedQuantity).HasColumnName("reserved_quantity");
        b.ToTable("stock_items", "inventory", t =>
        {
            t.HasCheckConstraint("ck_stock_available", "available_quantity >= 0");
            t.HasCheckConstraint("ck_stock_reserved", "reserved_quantity >= 0");
        });
    }
}
