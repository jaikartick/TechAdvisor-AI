
using TechAdvisorAI.Application.Assistant.Queries.AskAssistant;

namespace TechAdvisorAI.UnitTests.Application.Assistant;

public sealed class AskAssistantQueryValidatorTests
{
    private readonly AskAssistantQueryValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\r\n")]
    public void Validate_MissingQuestion_ReturnsValidationError(
        string? question)
    {
        // Arrange
        var query = new AskAssistantQuery(question!);

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);

        var error = Assert.Single(result.Errors);

        Assert.Equal(nameof(AskAssistantQuery.Question),
            error.PropertyName);

        Assert.Equal("Question is required.",
            error.ErrorMessage);
    }

    [Fact]
    public void Validate_ValidQuestion_ReturnsNoErrors()
    {
        // Arrange
        var query = new AskAssistantQuery(
            "Explain the difference between SATA and NVMe SSDs.");

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1999)]
    [InlineData(2000)]
    public void Validate_AllowedQuestionLength_ReturnsNoErrors(
        int length)
    {
        // Arrange
        var query = new AskAssistantQuery(
            new string('a', length));

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_QuestionExceedsMaximumLength_ReturnsError()
    {
        // Arrange
        var query = new AskAssistantQuery(
            new string('a', 2001));

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);

        var error = Assert.Single(result.Errors);

        Assert.Equal(nameof(AskAssistantQuery.Question),
            error.PropertyName);

        Assert.Equal(
            "Question must not exceed 2000 characters.",
            error.ErrorMessage);
    }
}
