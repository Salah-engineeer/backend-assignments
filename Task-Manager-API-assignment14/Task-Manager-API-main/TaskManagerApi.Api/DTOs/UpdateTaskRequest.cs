using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Api.DTOs;

/// <summary>
/// The shape clients must send to update a task's title and completion status.
/// </summary>
public class UpdateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
