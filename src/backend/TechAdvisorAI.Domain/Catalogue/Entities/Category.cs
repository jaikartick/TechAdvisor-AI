using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Catalogue.Entities
{
    public sealed class Category
    {
        private Category() { }

        public Category(string name, string slug, string? description)
        {
            Id = Guid.NewGuid();
            Name = Guard.Required(name, nameof(Name), 100);
            Slug = Guard.ValidSlug(slug, nameof(Slug), 120).ToLowerInvariant();
            Description = description;
        }

        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Slug { get; private set; } = string.Empty;
        public string? Description { get; private set; }

        public void Rename(string name)
        {
            Name = Guard.Required(
                name, nameof(Name), 100);
        }

        public void ChangeSlug(string slug)
        {
            Slug = Guard.ValidSlug(slug, nameof(Slug), 120);
        }

        public void UpdateDescription(string? description)
        {
            Description = description;
        }

        public void UpdateDetails(string name, string slug, string? description)
        {
            var updatedName = Guard.Required(name, nameof(Name), 100);
            var updatedSlug = Guard.ValidSlug(slug, nameof(Slug), 120).ToLowerInvariant();

            Name = updatedName;
            Slug = updatedSlug;
            Description = description;
        }
    }
}
