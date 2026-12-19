using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Domain.Catalogue.ValueObjects
{
    public class SkuTests
    {
        [Theory]
        [InlineData("LAP-001", "LAP-001")]
        [InlineData("lap-001", "LAP-001")]
        [InlineData(" LAP-001 ", "LAP-001")]
        [InlineData("LAP_001", "LAP_001")]
        [InlineData("LAP-001-002-003-004-005-006-007-008-009-001-002-03", "LAP-001-002-003-004-005-006-007-008-009-001-002-03")]
        public void Constructor_ValidSkuValue_CreatesSkuRecord(string skuValue, string expected)
        {
            // Act
            var sku = new Sku(skuValue);

            // Assert
            Assert.Equal(expected, sku.Value);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("LAP 001")]
        [InlineData("LAP@001")]
        [InlineData(null)]
        [InlineData("LAP-001-002-003-004-005-006-007-008-009-001-002-003")]
        public void Constructor_InvalidSkuValue_ThrowsDomainException(string? skuValue)
        {
            Assert.Throws<DomainException>(() => new Sku(skuValue!));
        }

        [Fact]
        public void Equality_SameNormalizedValues_ReturnsTrue()
        {
            var first = new Sku("lap-001");
            var second = new Sku("LAP-001");

            Assert.Equal(first, second);
            Assert.True(first == second);
        }

        [Fact]
        public void InEquality_DifferentNormalizedValues_ReturnsTrue()
        {
            var first = new Sku("lap-002");
            var second = new Sku("LAP-001");

            Assert.NotEqual(first, second);
            Assert.True(first != second);
        }
    }
}
