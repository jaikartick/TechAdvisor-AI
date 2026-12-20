
using TechAdvisorAI.Domain.Catalogue.Entities;
using TechAdvisorAI.Domain.Catalogue.ValueObjects;
using TechAdvisorAI.Domain.Common;

namespace TechAdvisorAI.UnitTests.Domain.Catalogue.Entities;

public class ProductTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    private static readonly Guid CategoryId =
        Guid.Parse("f81d4fae-7dec-11d0-a765-00a0c91e6bf6");

    private static Product CreateProduct()
    {
        return new Product(
            name: "Lenovo ThinkPad",
            slug: "lenovo-thinkpad",
            brand: "Lenovo",
            sku: new Sku("LAP-001"),
            categoryId: CategoryId,
            price: new Money(60000m, "INR"),
            description: "Business laptop",
            createdAt: CreatedAt);
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_ValidInputs_CreatesProduct()
    {
        var product = CreateProduct();

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Lenovo ThinkPad", product.Name);
        Assert.Equal("lenovo-thinkpad", product.Slug);
        Assert.Equal("Lenovo", product.Brand);
        Assert.Equal(new Sku("LAP-001"), product.Sku);
        Assert.Equal(CategoryId, product.CategoryId);
        Assert.Equal(new Money(60000m, "INR"), product.Price);
        Assert.Equal("Business laptop", product.Description);
        Assert.Equal(CreatedAt, product.CreatedAt);
        Assert.Equal(CreatedAt, product.UpdatedAt);
        Assert.False(product.IsActive);
        Assert.Empty(product.Specifications);
    }

    [Fact]
    public void Constructor_MultipleProducts_GeneratesUniqueIds()
    {
        var first = CreateProduct();
        var second = CreateProduct();

        Assert.NotEqual(first.Id, second.Id);
    }

    [Theory]
    [InlineData("", "lenovo-thinkpad", "Lenovo")]
    [InlineData(" ", "lenovo-thinkpad", "Lenovo")]
    [InlineData("ThinkPad", "invalid slug", "Lenovo")]
    [InlineData("ThinkPad", "thinkpad", "")]
    [InlineData("ThinkPad", "thinkpad", " ")]
    public void Constructor_InvalidDetails_ThrowsDomainException(
        string name, string slug, string brand)
    {
        Assert.Throws<DomainException>(() =>
            new Product(
                name,
                slug,
                brand,
                new Sku("LAP-001"),
                CategoryId,
                new Money(60000m, "INR"),
                null,
                CreatedAt));
    }

    [Fact]
    public void Constructor_EmptyCategoryId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Product(
                "ThinkPad",
                "thinkpad",
                "Lenovo",
                new Sku("LAP-001"),
                Guid.Empty,
                new Money(60000m, "INR"),
                null,
                CreatedAt));
    }

    [Fact]
    public void Constructor_NullSku_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Product(
                "ThinkPad",
                "thinkpad",
                "Lenovo",
                null!,
                CategoryId,
                new Money(60000m, "INR"),
                null,
                CreatedAt));
    }

    [Fact]
    public void Constructor_NullPrice_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Product(
                "ThinkPad",
                "thinkpad",
                "Lenovo",
                new Sku("LAP-001"),
                CategoryId,
                null!,
                null,
                CreatedAt));
    }

    [Fact]
    public void Constructor_DefaultTimestamp_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Product(
                "ThinkPad",
                "thinkpad",
                "Lenovo",
                new Sku("LAP-001"),
                CategoryId,
                new Money(60000m, "INR"),
                null,
                default));
    }

    [Fact]
    public void Constructor_NullDescription_CreatesProduct()
    {
        var product = new Product(
            "ThinkPad",
            "thinkpad",
            "Lenovo",
            new Sku("LAP-001"),
            CategoryId,
            new Money(60000m, "INR"),
            null,
            CreatedAt);

        Assert.Null(product.Description);
    }

    #endregion

    #region Product Details Tests

    [Fact]
    public void UpdateDetails_ValidInputs_UpdatesProduct()
    {
        var product = CreateProduct();
        var originalId = product.Id;
        var updatedAt = CreatedAt.AddMinutes(10);

        product.UpdateDetails(
            "Dell Latitude",
            "dell-latitude",
            "Dell",
            "Updated business laptop",
            updatedAt);

        Assert.Equal("Dell Latitude", product.Name);
        Assert.Equal("dell-latitude", product.Slug);
        Assert.Equal("Dell", product.Brand);
        Assert.Equal("Updated business laptop", product.Description);
        Assert.Equal(updatedAt, product.UpdatedAt);

        Assert.Equal(originalId, product.Id);
        Assert.Equal(CategoryId, product.CategoryId);
        Assert.Equal(new Sku("LAP-001"), product.Sku);
        Assert.Equal(new Money(60000m, "INR"), product.Price);
        Assert.Equal(CreatedAt, product.CreatedAt);
    }

    [Theory]
    [InlineData("", "dell-latitude", "Dell")]
    [InlineData("Dell Latitude", "invalid slug", "Dell")]
    [InlineData("Dell Latitude", "dell-latitude", "")]
    public void UpdateDetails_InvalidInputs_PreservesOriginalState(
        string name, string slug, string brand)
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.UpdateDetails(
                name,
                slug,
                brand,
                "Updated description",
                CreatedAt.AddMinutes(10)));

        Assert.Equal("Lenovo ThinkPad", product.Name);
        Assert.Equal("lenovo-thinkpad", product.Slug);
        Assert.Equal("Lenovo", product.Brand);
        Assert.Equal("Business laptop", product.Description);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    [Fact]
    public void UpdateDetails_EarlierTimestamp_PreservesOriginalState()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.UpdateDetails(
                "Dell Latitude",
                "dell-latitude",
                "Dell",
                "Updated description",
                CreatedAt.AddMinutes(-1)));

        Assert.Equal("Lenovo ThinkPad", product.Name);
        Assert.Equal("lenovo-thinkpad", product.Slug);
        Assert.Equal("Lenovo", product.Brand);
        Assert.Equal("Business laptop", product.Description);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    [Theory]
    [InlineData("Updated description")]
    [InlineData(null)]
    public void UpdateDescription_ValidInput_UpdatesDescription(
        string? description)
    {
        var product = CreateProduct();
        var updatedAt = CreatedAt.AddMinutes(10);

        product.UpdateDescription(description, updatedAt);

        Assert.Equal(description, product.Description);
        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void UpdateDescription_EarlierTimestamp_PreservesOriginalState()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.UpdateDescription(
                "Updated description",
                CreatedAt.AddMinutes(-1)));

        Assert.Equal("Business laptop", product.Description);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    #endregion

    #region Pricing Tests

    [Fact]
    public void ChangePrice_ValidMoney_UpdatesPrice()
    {
        var product = CreateProduct();
        var price = new Money(75000m, "INR");
        var updatedAt = CreatedAt.AddMinutes(10);

        product.ChangePrice(price, updatedAt);

        Assert.Equal(price, product.Price);
        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void ChangePrice_NullMoney_PreservesOriginalState()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.ChangePrice(
                null!,
                CreatedAt.AddMinutes(10)));

        Assert.Equal(new Money(60000m, "INR"), product.Price);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    [Fact]
    public void ChangePrice_EarlierTimestamp_PreservesOriginalState()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.ChangePrice(
                new Money(75000m, "INR"),
                CreatedAt.AddMinutes(-1)));

        Assert.Equal(new Money(60000m, "INR"), product.Price);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    [Fact]
    public void ChangePrice_TimestampBeforeLastUpdate_ThrowsDomainException()
    {
        var product = CreateProduct();
        var lastUpdatedAt = CreatedAt.AddMinutes(20);

        product.ChangePrice(
            new Money(65000m, "INR"),
            lastUpdatedAt);

        Assert.Throws<DomainException>(() =>
            product.ChangePrice(
                new Money(75000m, "INR"),
                CreatedAt.AddMinutes(10)));

        Assert.Equal(new Money(65000m, "INR"), product.Price);
        Assert.Equal(lastUpdatedAt, product.UpdatedAt);
    }

    #endregion

    #region Lifecycle Tests

    [Fact]
    public void Activate_InactiveProduct_ActivatesProduct()
    {
        var product = CreateProduct();
        var updatedAt = CreatedAt.AddMinutes(10);

        product.Activate(updatedAt);

        Assert.True(product.IsActive);
        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void Activate_AlreadyActive_PreservesUpdatedAt()
    {
        var product = CreateProduct();
        var activatedAt = CreatedAt.AddMinutes(10);

        product.Activate(activatedAt);
        product.Activate(activatedAt.AddMinutes(10));

        Assert.True(product.IsActive);
        Assert.Equal(activatedAt, product.UpdatedAt);
    }

    [Fact]
    public void Activate_EarlierTimestamp_PreservesOriginalState()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.Activate(CreatedAt.AddMinutes(-1)));

        Assert.False(product.IsActive);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ActiveProduct_DeactivatesProduct()
    {
        var product = CreateProduct();
        var activatedAt = CreatedAt.AddMinutes(10);
        var deactivatedAt = activatedAt.AddMinutes(10);

        product.Activate(activatedAt);
        product.Deactivate(deactivatedAt);

        Assert.False(product.IsActive);
        Assert.Equal(deactivatedAt, product.UpdatedAt);
    }

    [Fact]
    public void Deactivate_AlreadyInactive_PreservesUpdatedAt()
    {
        var product = CreateProduct();

        product.Deactivate(CreatedAt.AddMinutes(10));

        Assert.False(product.IsActive);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    [Fact]
    public void Deactivate_EarlierTimestamp_PreservesOriginalState()
    {
        var product = CreateProduct();
        var activatedAt = CreatedAt.AddMinutes(10);

        product.Activate(activatedAt);

        Assert.Throws<DomainException>(() =>
            product.Deactivate(CreatedAt.AddMinutes(5)));

        Assert.True(product.IsActive);
        Assert.Equal(activatedAt, product.UpdatedAt);
    }

    #endregion

    #region Add Specification Tests

    [Fact]
    public void AddSpecification_ValidSpecification_AddsSpecification()
    {
        var product = CreateProduct();
        var specification = new Specification("RAM", "16 GB");
        var updatedAt = CreatedAt.AddMinutes(10);

        product.AddSpecification(specification, updatedAt);

        Assert.Equal(
            specification,
            Assert.Single(product.Specifications));

        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void AddSpecification_DifferentNames_AddsAllSpecifications()
    {
        var product = CreateProduct();

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            CreatedAt.AddMinutes(10));

        product.AddSpecification(
            new Specification("Storage", "512 GB"),
            CreatedAt.AddMinutes(20));

        Assert.Equal(2, product.Specifications.Count);

        Assert.Contains(
            new Specification("RAM", "16 GB"),
            product.Specifications);

        Assert.Contains(
            new Specification("Storage", "512 GB"),
            product.Specifications);
    }

    [Theory]
    [InlineData("RAM")]
    [InlineData("ram")]
    [InlineData(" Ram ")]
    public void AddSpecification_DuplicateName_PreservesOriginalState(
        string name)
    {
        var product = CreateProduct();
        var updatedAt = CreatedAt.AddMinutes(10);

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            updatedAt);

        Assert.Throws<DomainException>(() =>
            product.AddSpecification(
                new Specification(name, "32 GB"),
                updatedAt.AddMinutes(10)));

        var specification = Assert.Single(product.Specifications);

        Assert.Equal("RAM", specification.Name);
        Assert.Equal("16 GB", specification.Value);
        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void AddSpecification_NullSpecification_ThrowsDomainException()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.AddSpecification(
                null!,
                CreatedAt.AddMinutes(10)));

        Assert.Empty(product.Specifications);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    [Fact]
    public void AddSpecification_EarlierTimestamp_PreservesOriginalState()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.AddSpecification(
                new Specification("RAM", "16 GB"),
                CreatedAt.AddMinutes(-1)));

        Assert.Empty(product.Specifications);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    #endregion

    #region Update Specification Tests

    [Theory]
    [InlineData("RAM")]
    [InlineData("ram")]
    [InlineData(" Ram ")]
    public void UpdateSpecification_ExistingName_UpdatesValue(
        string name)
    {
        var product = CreateProduct();
        var original = new Specification("RAM", "16 GB");
        var updatedAt = CreatedAt.AddMinutes(20);

        product.AddSpecification(
            original,
            CreatedAt.AddMinutes(10));

        product.UpdateSpecification(name, "32 GB", updatedAt);

        var updated = Assert.Single(product.Specifications);

        Assert.Equal("RAM", updated.Name);
        Assert.Equal("32 GB", updated.Value);
        Assert.Equal("16 GB", original.Value);
        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void UpdateSpecification_NonexistentName_ThrowsDomainException()
    {
        var product = CreateProduct();

        Assert.Throws<DomainException>(() =>
            product.UpdateSpecification(
                "RAM",
                "32 GB",
                CreatedAt.AddMinutes(10)));

        Assert.Empty(product.Specifications);
        Assert.Equal(CreatedAt, product.UpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void UpdateSpecification_InvalidValue_PreservesOriginalState(
        string? value)
    {
        var product = CreateProduct();
        var updatedAt = CreatedAt.AddMinutes(10);

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            updatedAt);

        Assert.Throws<DomainException>(() =>
            product.UpdateSpecification(
                "RAM",
                value!,
                updatedAt.AddMinutes(10)));

        Assert.Equal(
            new Specification("RAM", "16 GB"),
            Assert.Single(product.Specifications));

        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void UpdateSpecification_EarlierTimestamp_PreservesOriginalState()
    {
        var product = CreateProduct();
        var updatedAt = CreatedAt.AddMinutes(10);

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            updatedAt);

        Assert.Throws<DomainException>(() =>
            product.UpdateSpecification(
                "RAM",
                "32 GB",
                CreatedAt.AddMinutes(5)));

        Assert.Equal(
            new Specification("RAM", "16 GB"),
            Assert.Single(product.Specifications));

        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    #endregion

    #region Remove Specification Tests

    [Theory]
    [InlineData("RAM")]
    [InlineData("ram")]
    [InlineData(" Ram ")]
    public void RemoveSpecification_ExistingName_RemovesSpecification(
        string name)
    {
        var product = CreateProduct();
        var updatedAt = CreatedAt.AddMinutes(30);

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            CreatedAt.AddMinutes(10));

        product.AddSpecification(
            new Specification("Storage", "512 GB"),
            CreatedAt.AddMinutes(20));

        product.RemoveSpecification(name, updatedAt);

        Assert.Equal(
            new Specification("Storage", "512 GB"),
            Assert.Single(product.Specifications));

        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void RemoveSpecification_NonexistentName_ThrowsDomainException()
    {
        var product = CreateProduct();
        var updatedAt = CreatedAt.AddMinutes(10);

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            updatedAt);

        Assert.Throws<DomainException>(() =>
            product.RemoveSpecification(
                "Storage",
                updatedAt.AddMinutes(10)));

        Assert.Equal(
            new Specification("RAM", "16 GB"),
            Assert.Single(product.Specifications));

        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    [Fact]
    public void RemoveSpecification_EarlierTimestamp_PreservesOriginalState()
    {
        var product = CreateProduct();
        var updatedAt = CreatedAt.AddMinutes(10);

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            updatedAt);

        Assert.Throws<DomainException>(() =>
            product.RemoveSpecification(
                "RAM",
                CreatedAt.AddMinutes(5)));

        Assert.Equal(
            new Specification("RAM", "16 GB"),
            Assert.Single(product.Specifications));

        Assert.Equal(updatedAt, product.UpdatedAt);
    }

    #endregion

    #region Collection Encapsulation Tests

    [Fact]
    public void Specifications_ExternalAdd_CannotModifyCollection()
    {
        var product = CreateProduct();

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            CreatedAt.AddMinutes(10));

        if (product.Specifications is ICollection<Specification> collection)
        {
            Assert.Throws<NotSupportedException>(() =>
                collection.Add(
                    new Specification("Storage", "512 GB")));
        }

        Assert.Single(product.Specifications);
    }

    [Fact]
    public void Specifications_ExternalClear_CannotModifyCollection()
    {
        var product = CreateProduct();

        product.AddSpecification(
            new Specification("RAM", "16 GB"),
            CreatedAt.AddMinutes(10));

        if (product.Specifications is ICollection<Specification> collection)
        {
            Assert.Throws<NotSupportedException>(
                () => collection.Clear());
        }

        Assert.Single(product.Specifications);
    }

    #endregion
}
