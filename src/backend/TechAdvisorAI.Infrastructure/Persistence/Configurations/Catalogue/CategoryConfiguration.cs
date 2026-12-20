using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechAdvisorAI.Domain.Catalogue.Entities;

namespace TechAdvisorAI.Infrastructure.Persistence.Configurations.Catalogue;

public sealed class CategoryConfiguration
    : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories", "catalogue");

        builder.HasKey(category => category.Id);

        builder.Property(category => category.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(category => category.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(category => category.Slug)
            .HasColumnName("slug")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(category => category.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.HasIndex(category => category.Slug)
            .IsUnique()
            .HasDatabaseName("ux_categories_slug");

        builder.Property<uint>("Version")
            .HasColumnName("xmin")
            .IsRowVersion();
    }
}