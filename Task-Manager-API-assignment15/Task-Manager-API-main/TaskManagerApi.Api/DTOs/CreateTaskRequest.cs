namespace TaskManagerApi.Api.DTOs;

/// <summary>
/// The shape clients must send to create a task. Only Title and an optional
/// DueDate exist here - there's no id or createdAt field to even tamper with.
/// Validation lives in CreateTaskRequestValidator (FluentValidation), not here -
/// keeping DataAnnotations off this class avoids duplicate error messages.
/// </summary>
public class CreateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
}
