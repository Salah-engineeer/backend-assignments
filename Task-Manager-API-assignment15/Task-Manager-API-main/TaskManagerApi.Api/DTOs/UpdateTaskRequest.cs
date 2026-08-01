namespace TaskManagerApi.Api.DTOs;

/// <summary>
/// The shape clients must send to update a task's title, completion status,
/// and due date. Validation lives in UpdateTaskRequestValidator (FluentValidation).
/// </summary>
public class UpdateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }
}
