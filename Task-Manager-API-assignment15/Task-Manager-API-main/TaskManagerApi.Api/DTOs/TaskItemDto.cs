namespace TaskManagerApi.Api.DTOs;

/// <summary>
/// The shape of a task returned to clients. Deliberately excludes internal
/// details like <c>UserId</c>/<c>User</c> navigation data.
/// </summary>
public class TaskItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
}
