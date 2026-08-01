namespace TaskManagerApi.Api.Models.Entities;

/// <summary>
/// A single task tracked by the API.
/// </summary>
public class TaskItem
{
    /// <summary>The task's unique id. Assigned by the server; ignored on create.</summary>
    public int Id { get; set; }

    /// <summary>The task's title. Required.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Whether the task has been completed.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>When the task was created, in UTC. Assigned by the server; ignored on create.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Optional due date for the task, in UTC.</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>The id of the user this task belongs to.</summary>
    public int UserId { get; set; }

    /// <summary>The user this task belongs to.</summary>
    public User? User { get; set; }
}
