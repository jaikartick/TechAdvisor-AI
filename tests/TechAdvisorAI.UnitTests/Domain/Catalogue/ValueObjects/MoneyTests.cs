using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Domain.Catalogue.ValueObjects
{
    public class MoneyTests
    {
        [Fact]
        public void Constructor_ValidAmount_CreatesMoney()
        {
            // Arrange
            decimal amount = 1500m;
            string currency = "INR";

            // Act
            var money = new Money(amount, currency);

            // Assert
            Assert.Equal(amount, money.Amount);
            Assert.Equal(currency, money.Currency);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("IN")]
        [InlineData("123")]
        [InlineData("U1D")]
        [InlineData("INRUSD")]
        [InlineData(null)]
        public void Constructor_InvalidCurrency_ThrowsDomainException(string? currency)
        {
            Assert.Throws<DomainException>(() => new Money(1500m, currency!));
        }

        [Fact]
        public void Constructor_NegativeAmount_ThrowsDomainException()
        {
            Assert.Throws<DomainException>(() => new Money(-100m, "INR"));
        }

        [Fact]
        public void Equality_SameNormalizedValues_ReturnsTrue()
        {
            var first = new Money(1000m, "INR");
            var second = new Money(1000m, "INR");

            Assert.Equal(first, second);
            Assert.True(first == second);
        }

        [Theory]
        [InlineData(500, "INR")]
        [InlineData(1000.50, "INR")]
        [InlineData(1000, "USD")]
        public void InEquality_DifferentPriceOrCurrencyValues_ReturnsTrue(decimal money, string currency)
        {
            var first = new Money(money, currency);
            var second = new Money(1000m, "INR");

            Assert.NotEqual(first, second);
            Assert.True(first != second);
        }
    }
}
