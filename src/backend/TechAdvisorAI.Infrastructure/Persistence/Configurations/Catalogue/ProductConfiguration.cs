using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;

namespace TechAdvisorAI.Infrastructure.Persistence.Configurations.Catalogue;

public sealed class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        ConfigureTable(builder);
        ConfigureProperties(builder);
        ConfigureSku(builder);
        ConfigurePrice(builder);
        ConfigureRelationships(builder);
        ConfigureSpecifications(builder);
        ConfigureIndexes(builder);
        ConfigureConcurrency(builder);
    }

    private static void ConfigureTable(
        EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products", "catalogue", table =>
        {
            table.HasCheckConstraint(
                "ck_products_price_non_negative",
                "price_amount >= 0");

            table.HasCheckConstraint(
                "ck_products_currency_format",
                "price_currency ~ '^[A-Z]{3}$'");

            table.HasCheckConstraint(
                "ck_products_valid_timestamps",
                "updated_at >= created_at");
        });

        builder.HasKey(product => product.Id);
    }

    private static void ConfigureProperties(
        EntityTypeBuilder<Product> builder)
    {
        builder.Property(product => product.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(product => product.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(product => product.Slug)
            .HasColumnName("slug")
            .HasMaxLength(220)
            .IsRequired();

        builder.Property(product => product.Brand)
            .HasColumnName("brand")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(product => product.CategoryId)
            .HasColumnName("category_id")
            .IsRequired();

        builder.Property(product => product.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.Property(product => product.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(product => product.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(product => product.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();
    }

    private static void ConfigureSku(
        EntityTypeBuilder<Product> builder)
    {
        builder.Property(product => product.Sku)
            .HasConversion(
                sku => sku.Value,
                value => new Sku(value))
            .HasColumnName("sku")
            .HasMaxLength(50)
            .IsRequired();
    }

    private static void ConfigurePrice(
        EntityTypeBuilder<Product> builder)
    {
        builder.ComplexProperty(product => product.Price, price =>
        {
            price.IsRequired();

            price.Property(money => money.Amount)
                .HasColumnName("price_amount")
                .HasColumnType("numeric")
                .IsRequired();

            price.Property(money => money.Currency)
                .HasColumnName("price_currency")
                .HasMaxLength(3)
                .IsRequired();
        });
    }

    private static void ConfigureRelationships(
        EntityTypeBuilder<Product> builder)
    {
        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(product => product.CategoryId)
            .HasConstraintName("fk_products_categories")
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureSpecifications(
        EntityTypeBuilder<Product> builder)
    {
        builder.OwnsMany(
            product => product.Specifications,
            specification =>
            {
                specification.ToTable(
                    "product_specifications",
                    "catalogue");

                specification.WithOwner()
                    .HasForeignKey("ProductId");

                specification.Property<Guid>("ProductId")
                    .HasColumnName("product_id");

                specification.Property<Guid>("Id")
                    .HasColumnName("id")
                    .ValueGeneratedOnAdd();

                specification.HasKey("Id");

                specification.Property(item => item.Name)
                    .HasColumnName("name")
                    .HasMaxLength(100)
                    .IsRequired();

                specification.Property(item => item.Value)
                    .HasColumnName("value")
                    .HasMaxLength(500)
                    .IsRequired();

                specification.Property<string>("NormalizedName")
                    .HasColumnName("normalized_name")
                    .HasMaxLength(100)
                    .HasComputedColumnSql(
                        "lower(name)",
                        stored: true)
                    .IsRequired();

                specification.HasIndex(
                        "ProductId",
                        "NormalizedName")
                    .IsUnique()
                    .HasDatabaseName(
                        "ux_product_specifications_product_name");
            });

        builder.Navigation(product => product.Specifications)
            .HasField("_specifications")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureIndexes(
        EntityTypeBuilder<Product> builder)
    {
        builder.HasIndex(product => product.Sku)
            .IsUnique()
            .HasDatabaseName("ux_products_sku");

        builder.HasIndex(product => product.Slug)
            .IsUnique()
            .HasDatabaseName("ux_products_slug");

        builder.HasIndex(product => product.CategoryId)
            .HasDatabaseName("ix_products_category_id");

        builder.HasIndex(product => product.Brand)
            .HasDatabaseName("ix_products_brand");

        builder.HasIndex(product => new
        {
            product.IsActive,
            product.CategoryId
        })
            .HasDatabaseName(
                "ix_products_is_active_category_id");
    }

    private static void ConfigureConcurrency(
        EntityTypeBuilder<Product> builder)
    {
        builder.Property<uint>("Version")
            .HasColumnName("xmin")
            .IsRowVersion();
    }
}