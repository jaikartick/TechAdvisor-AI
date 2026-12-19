using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Catalogue.ValueObjects
{
    public sealed record Specification
    {
        public string Name { get; }
        public string Value { get; }

        public Specification(string name, string value)
        {
            Name = Guard.Required(name, nameof(Name), 100);
            Value = Guard.Required(value, nameof(Value), 500);
        }
    }
}
