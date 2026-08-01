using TaskManagerApi.Api.DTOs;
using TaskManagerApi.Api.Validators;
using Xunit;

namespace TaskManagerApi.Tests.Validators;

public class CreateTaskRequestValidatorTests
{
    private readonly CreateTaskRequestValidator _validator = new();

    [Fact]
    public void EmptyTitle_IsInvalid_WithRequiredMessage()
    {
        var request = new CreateTaskRequest { Title = "" };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage == "Title is required.");
    }

    [Fact]
    public void TitleOver200Characters_IsInvalid_WithMaxLengthMessage()
    {
        var request = new CreateTaskRequest { Title = new string('a', 201) };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage == "Title must be 200 characters or fewer.");
    }

    [Fact]
    public void TitleContainingHtmlTag_IsInvalid_WithHtmlTagMessage()
    {
        var request = new CreateTaskRequest { Title = "Buy milk <script>alert(1)</script>" };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage == "Title must not contain HTML tags.");
    }

    [Fact]
    public void TitleWithComparisonOperators_IsValid_NotFlaggedAsHtml()
    {
        // Regression test: "<" and ">" used as math operators must not be
        // mistaken for an HTML tag.
        var request = new CreateTaskRequest { Title = "Score: 5 < 10 > 3" };

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void PastDueDate_IsInvalid_WithFutureDateMessage()
    {
        var request = new CreateTaskRequest { Title = "Buy milk", DueDate = DateTime.UtcNow.AddDays(-1) };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "DueDate" && e.ErrorMessage == "Due date must be in the future.");
    }

    [Fact]
    public void NoDueDateProvided_DueDateRuleIsSkipped()
    {
        var request = new CreateTaskRequest { Title = "Buy milk", DueDate = null };

        var result = _validator.Validate(request);

        Assert.DoesNotContain(result.Errors, e => e.PropertyName == "DueDate");
    }

    [Fact]
    public void ValidRequest_IsValid_WithNoErrors()
    {
        var request = new CreateTaskRequest { Title = "Buy milk", DueDate = DateTime.UtcNow.AddDays(3) };

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }
}
