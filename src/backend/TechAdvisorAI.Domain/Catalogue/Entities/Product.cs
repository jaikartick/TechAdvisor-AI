using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Catalogue.Entities
{
    public sealed class Product
    {
        private readonly List<Specification> _specifications = [];

        private Product() { }

        public Product(string name, string slug, string brand, Sku sku, Guid categoryId, Money price, string? description, DateTimeOffset createdAt)
        {
            Id = Guid.NewGuid();
            Name = Guard.Required(name, nameof(Name), 200);
            Slug = Guard.ValidSlug(slug, nameof(Slug), 220);
            Brand = Guard.Required(brand, nameof(Brand), 100);
            Sku = Guard.NotNull(sku, nameof(Sku));
            CategoryId = Guard.NonEmpty(categoryId, nameof(CategoryId));
            Price = Guard.NotNull(price, nameof(Price));
            Description = description;
            CreatedAt = Guard.ValidTimestamp(createdAt, nameof(CreatedAt));
            UpdatedAt = ValidateUpdatedAt(createdAt);
        }

        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;
        public string Brand { get; private set; } = string.Empty;
        public Sku Sku { get; private set; } = null!;
        public Guid CategoryId { get; private set; }
        public Money Price { get; private set; } = null!;
        public string? Description { get; private set; }
        public bool IsActive { get; private set; } = false;
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; private set; }

        public IReadOnlyCollection<Specification> Specifications => _specifications.AsReadOnly();

        public void ChangePrice(Money price, DateTimeOffset updatedAt)
        {
            var validatedPrice = Guard.NotNull(price, nameof(Price));
            var validatedTimestamp = ValidateUpdatedAt(updatedAt);

            Price = validatedPrice;
            UpdatedAt = validatedTimestamp;
        }

        public void UpdateDetails(string name, string slug, string brand, string? description, DateTimeOffset updatedAt)
        {
            var validatedName = Guard.Required(
                name, nameof(Name), 200);

            var validatedSlug = Guard.ValidSlug(
                slug, nameof(Slug), 220);

            var validatedBrand = Guard.Required(
                brand, nameof(Brand), 100);

            var validatedTimestamp = ValidateUpdatedAt(updatedAt);

            Name = validatedName;
            Slug = validatedSlug;
            Brand = validatedBrand;
            Description = description;
            UpdatedAt = validatedTimestamp;
        }

        public void UpdateDescription(string? description, DateTimeOffset updatedAt)
        {
            var validatedTimestamp = ValidateUpdatedAt(updatedAt);

            Description = description;
            UpdatedAt = validatedTimestamp;
        }

        public void AddSpecification(
        Specification specification,
        DateTimeOffset updatedAt)
        {
            Guard.NotNull(
                specification, nameof(specification));

            if (FindSpecificationIndex(specification.Name) >= 0)
            {
                throw new DomainException(
                    $"Specification '{specification.Name}' already exists.");
            }

            var validatedTimestamp = ValidateUpdatedAt(updatedAt);

            _specifications.Add(specification);
            UpdatedAt = validatedTimestamp;
        }

        public void UpdateSpecification(
            string name,
            string value,
            DateTimeOffset updatedAt)
        {
            var validatedName = Guard.Required(
                name, nameof(name), 100);

            var index = FindSpecificationIndex(validatedName);

            if (index < 0)
            {
                throw new DomainException(
                    $"Specification '{validatedName}' was not found.");
            }

            var replacement = new Specification(
                _specifications[index].Name, value);

            var validatedTimestamp = ValidateUpdatedAt(updatedAt);

            _specifications[index] = replacement;
            UpdatedAt = validatedTimestamp;
        }

        public void RemoveSpecification(
            string name,
            DateTimeOffset updatedAt)
        {
            var validatedName = Guard.Required(
                name, nameof(name), 100);

            var index = FindSpecificationIndex(validatedName);

            if (index < 0)
            {
                throw new DomainException(
                    $"Specification '{validatedName}' was not found.");
            }

            var validatedTimestamp = ValidateUpdatedAt(updatedAt);

            _specifications.RemoveAt(index);
            UpdatedAt = validatedTimestamp;
        }

        // Internal helpers

        private int FindSpecificationIndex(string name)
        {
            return _specifications.FindIndex(s =>
                string.Equals(
                    s.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase));
        }

        public void Activate(DateTimeOffset updatedAt)
        {
            if (IsActive)
                return;

            var validatedTimestamp = ValidateUpdatedAt(updatedAt);

            IsActive = true;
            UpdatedAt = validatedTimestamp;
        }

        public void Deactivate(DateTimeOffset updatedAt)
        {
            if (!IsActive)
                return;

            var validatedTimestamp = ValidateUpdatedAt(updatedAt);

            IsActive = false;
            UpdatedAt = validatedTimestamp;
        }

        private DateTimeOffset ValidateUpdatedAt(DateTimeOffset updatedAt)
        {
            return Guard.ValidTimestamp(updatedAt, nameof(UpdatedAt), UpdatedAt);
        }
    }
}
