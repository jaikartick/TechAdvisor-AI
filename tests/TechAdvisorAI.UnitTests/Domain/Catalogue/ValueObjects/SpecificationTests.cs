
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Domain.Catalogue.ValueObjects;

public class SpecificationTests
{
    [Theory]
    [InlineData("RAM", "16 GB")]
    [InlineData("Storage", "512 GB")]
    [InlineData("Processor", "Intel Core i5")]
    public void Constructor_ValidValues_CreatesSpecification(
        string name, string value)
    {
        var specification = new Specification(name, value);

        Assert.Equal(name, specification.Name);
        Assert.Equal(value, specification.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_InvalidName_ThrowsDomainException(
        string? name)
    {
        Assert.Throws<DomainException>(
            () => new Specification(name!, "16 GB"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_InvalidValue_ThrowsDomainException(
        string? value)
    {
        Assert.Throws<DomainException>(
            () => new Specification("RAM", value!));
    }

    [Fact]
    public void Constructor_Whitespace_TrimsNameAndValue()
    {
        var specification = new Specification(
            " RAM ", " 16 GB ");

        Assert.Equal("RAM", specification.Name);
        Assert.Equal("16 GB", specification.Value);
    }

    [Fact]
    public void Constructor_MaximumLengths_CreatesSpecification()
    {
        var name = new string('A', 100);
        var value = new string('B', 500);

        var specification = new Specification(name, value);

        Assert.Equal(name, specification.Name);
        Assert.Equal(value, specification.Value);
    }

    [Fact]
    public void Constructor_NameExceedsLimit_ThrowsDomainException()
    {
        var name = new string('A', 101);

        Assert.Throws<DomainException>(
            () => new Specification(name, "16 GB"));
    }

    [Fact]
    public void Constructor_ValueExceedsLimit_ThrowsDomainException()
    {
        var value = new string('A', 501);

        Assert.Throws<DomainException>(
            () => new Specification("RAM", value));
    }

    [Fact]
    public void Equality_SameValues_ReturnsTrue()
    {
        var first = new Specification("RAM", "16 GB");
        var second = new Specification("RAM", "16 GB");

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Equality_DifferentNames_ReturnsFalse()
    {
        var first = new Specification("RAM", "16 GB");
        var second = new Specification("Storage", "16 GB");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentValues_ReturnsFalse()
    {
        var first = new Specification("RAM", "16 GB");
        var second = new Specification("RAM", "32 GB");

        Assert.NotEqual(first, second);
    }
}
