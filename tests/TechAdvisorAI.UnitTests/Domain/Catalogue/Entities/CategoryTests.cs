
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Common;
using Xunit;

namespace TechAdvisorAI.UnitTests.Domain.Catalogue.Entities;

public class CategoryTests
{
    private static Category CreateCategory()
    {
        return new Category(
            "Laptops",
            "laptops",
            "Laptop computers");
    }

    [Fact]
    public void Constructor_ValidInputs_CreatesCategory()
    {
        var category = CreateCategory();

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Laptops", category.Name);
        Assert.Equal("laptops", category.Slug);
        Assert.Equal("Laptop computers", category.Description);
    }

    [Fact]
    public void Constructor_MultipleCategories_GeneratesUniqueIds()
    {
        var first = CreateCategory();
        var second = CreateCategory();

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Constructor_NullDescription_CreatesCategory()
    {
        var category = new Category(
            "Laptops", "laptops", null);

        Assert.Null(category.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_InvalidName_ThrowsDomainException(
        string? name)
    {
        Assert.Throws<DomainException>(
            () => new Category(name!, "laptops", null));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("invalid slug")]
    [InlineData("invalid@slug")]
    [InlineData("-laptops")]
    [InlineData("laptops-")]
    [InlineData("gaming--laptops")]
    [InlineData(null)]
    public void Constructor_InvalidSlug_ThrowsDomainException(string? slug)
    {
        Assert.Throws<DomainException>(
            () => new Category("Laptops", slug!, null));
    }

    [Fact]
    public void Constructor_UppercaseSlug_NormalizesSlug()
    {
        var category = new Category(
            "Gaming Laptops", " GAMING-LAPTOPS ", null);

        Assert.Equal("gaming-laptops", category.Slug);
    }

    [Fact]
    public void Constructor_MaximumLengths_CreatesCategory()
    {
        var name = new string('A', 100);
        var slug = new string('a', 120);

        var category = new Category(name, slug, null);

        Assert.Equal(name, category.Name);
        Assert.Equal(slug, category.Slug);
    }

    [Fact]
    public void Constructor_NameExceedsLimit_ThrowsDomainException()
    {
        var name = new string('A', 101);

        Assert.Throws<DomainException>(
            () => new Category(name, "laptops", null));
    }

    [Fact]
    public void Constructor_SlugExceedsLimit_ThrowsDomainException()
    {
        var slug = new string('a', 121);

        Assert.Throws<DomainException>(
            () => new Category("Laptops", slug, null));
    }

    [Fact]
    public void ChangeSlug_ValidSlug_UpdatesSlug()
    {
        var category = CreateCategory();

        category.ChangeSlug("GAMING-LAPTOPS");

        Assert.Equal("gaming-laptops", category.Slug);
    }

    [Fact]
    public void ChangeSlug_InvalidSlug_PreservesOriginalState()
    {
        var category = CreateCategory();

        Assert.Throws<DomainException>(
            () => category.ChangeSlug("invalid slug"));

        Assert.Equal("laptops", category.Slug);
    }

    [Theory]
    [InlineData("Updated description")]
    [InlineData(null)]
    public void UpdateDescription_ValidInput_UpdatesDescription(
        string? description)
    {
        var category = CreateCategory();

        category.UpdateDescription(description);

        Assert.Equal(description, category.Description);
    }
}
