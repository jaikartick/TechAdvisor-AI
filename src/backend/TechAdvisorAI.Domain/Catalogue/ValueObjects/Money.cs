using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.Domain.Catalogue.ValueObjects
{
    public sealed record Money
    {
        public decimal Amount { get; }
        public string Currency { get; }

        public Money(decimal amount, string currency)
        {
            Amount = Guard.NonNegative(amount, nameof(Amount));

            Currency = Guard.CurrencyCode(currency, nameof(Currency));
        }
    }
}
