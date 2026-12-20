using Microsoft.EntityFrameworkCore;
using Npgsql;
using TechAdvisorAI.Application.Common.Exceptions;
using TechAdvisorAI.Application.Common.Interfaces;
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;

namespace TechAdvisorAI.Infrastructure.Persistence;

public sealed class TechAdvisorDbContext(
    DbContextOptions<TechAdvisorDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(TechAdvisorDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return await SaveChangesAsync(
            acceptAllChangesOnSuccess: true,
            cancellationToken: cancellationToken);
    }

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        EnsureProductAggregateConcurrency();

        try
        {
            return await base.SaveChangesAsync(
                acceptAllChangesOnSuccess,
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConflictException(
                "The resource was modified by another operation. " +
                "Reload the resource and try again.",
                exception);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            } postgresException)
        {
            throw new ConflictException(
                GetUniqueConstraintMessage(
                    postgresException.ConstraintName),
                exception);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation
            })
        {
            throw new ConflictException(
                "The operation conflicts with an existing " +
                "resource relationship.",
                exception);
        }
    }

    private void EnsureProductAggregateConcurrency()
    {
        ChangeTracker.DetectChanges();

        var modifiedProductIds = ChangeTracker
            .Entries<Specification>()
            .Where(entry =>
                entry.State is EntityState.Added
                    or EntityState.Modified
                    or EntityState.Deleted)
            .Select(entry =>
                entry.State == EntityState.Deleted
                    ? entry.Property<Guid>("ProductId").OriginalValue
                    : entry.Property<Guid>("ProductId").CurrentValue)
            .ToHashSet();

        if (modifiedProductIds.Count == 0)
        {
            return;
        }

        foreach (var productEntry in
                 ChangeTracker.Entries<Product>())
        {
            if (productEntry.State is
                EntityState.Added or EntityState.Deleted)
            {
                continue;
            }

            if (modifiedProductIds.Contains(
                    productEntry.Entity.Id))
            {
                productEntry
                    .Property(product => product.UpdatedAt)
                    .IsModified = true;
            }
        }
    }

    private static string GetUniqueConstraintMessage(
        string? constraintName)
    {
        return constraintName switch
        {
            "ux_categories_slug" =>
                "A category with the same slug already exists.",

            "ux_products_slug" =>
                "A product with the same slug already exists.",

            "ux_products_sku" =>
                "A product with the same SKU already exists.",

            "ux_product_specifications_product_name" =>
                "A specification with the same name already exists.",

            _ =>
                "A resource with the same unique value already exists."
        };
    }
}