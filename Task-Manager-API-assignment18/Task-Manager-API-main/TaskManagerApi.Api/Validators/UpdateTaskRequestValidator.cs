using System.Text.RegularExpressions;
using FluentValidation;
using TaskManagerApi.Api.DTOs;

namespace TaskManagerApi.Api.Validators;

public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    private static readonly Regex HtmlTagPattern = new(@"<\/?[a-zA-Z][^>]*>", RegexOptions.Compiled);

    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must be 200 characters or fewer.")
            .Must(title => !HtmlTagPattern.IsMatch(title)).WithMessage("Title must not contain HTML tags.");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future.")
            .When(x => x.DueDate.HasValue);
    }
}
