using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Catalogue.ValueObjects
{
    public sealed record Sku
    {
        public string Value { get; }

        public Sku(string value)
        {
            var normalizedValue = Guard.Required(value, nameof(Sku), 50);

            if(!normalizedValue.All(n => char.IsAsciiLetterOrDigit(n) || n == '-' || n == '_'))
            {
                throw new DomainException("SKU can contain only letters, numbers, hyphens and underscores.");
            }

            Value = normalizedValue.ToUpperInvariant();
        }

        public override string ToString() => Value;
    }
}
