using TaskManagerApi.Api.DTOs;
using TaskManagerApi.Api.Validators;
using Xunit;

namespace TaskManagerApi.Tests.Validators;

public class UpdateTaskRequestValidatorTests
{
    private readonly UpdateTaskRequestValidator _validator = new();

    [Fact]
    public void EmptyTitle_IsInvalid_WithRequiredMessage()
    {
        var request = new UpdateTaskRequest { Title = "", IsCompleted = false };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage == "Title is required.");
    }

    [Fact]
    public void TitleOver200Characters_IsInvalid_WithMaxLengthMessage()
    {
        var request = new UpdateTaskRequest { Title = new string('a', 201), IsCompleted = false };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage == "Title must be 200 characters or fewer.");
    }

    [Fact]
    public void TitleContainingHtmlTag_IsInvalid_WithHtmlTagMessage()
    {
        var request = new UpdateTaskRequest { Title = "<b>Buy milk</b>", IsCompleted = false };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title" && e.ErrorMessage == "Title must not contain HTML tags.");
    }

    [Fact]
    public void PastDueDate_IsInvalid_WithFutureDateMessage()
    {
        var request = new UpdateTaskRequest
        {
            Title = "Buy milk",
            IsCompleted = false,
            DueDate = DateTime.UtcNow.AddDays(-1)
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "DueDate" && e.ErrorMessage == "Due date must be in the future.");
    }

    [Fact]
    public void ValidRequest_IsValid_WithNoErrors()
    {
        var request = new UpdateTaskRequest
        {
            Title = "Buy milk",
            IsCompleted = true,
            DueDate = DateTime.UtcNow.AddDays(3)
        };

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }
}
