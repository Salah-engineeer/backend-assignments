namespace TaskManagerApi.Api.Models.Entities;

/// <summary>
/// A user who owns tasks.
/// </summary>
public class User
{
    /// <summary>The user's unique id. Assigned by the database.</summary>
    public int Id { get; set; }

    /// <summary>The user's display name. Required.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>The user's email address. Required.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>When the user was created, in UTC. Defaulted by the database.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>The tasks that belong to this user.</summary>
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
