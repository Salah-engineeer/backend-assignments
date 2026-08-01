using System.Text.RegularExpressions;
using FluentValidation;
using TaskManagerApi.Api.DTOs;

namespace TaskManagerApi.Api.Validators;

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    // Matches HTML-tag-shaped substrings like <script>, </div>, <br/> -
    // requires the first character after '<' to be a letter or '/', so
    // ordinary text like "5 < 10 > 3" isn't flagged as a tag.
    private static readonly Regex HtmlTagPattern = new(@"<\/?[a-zA-Z][^>]*>", RegexOptions.Compiled);

    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title must be 200 characters or fewer.")
            .Must(title => !HtmlTagPattern.IsMatch(title))
            .WithMessage("Title must not contain HTML tags.");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Due date must be in the future.")
            .When(x => x.DueDate.HasValue);
    }
}
