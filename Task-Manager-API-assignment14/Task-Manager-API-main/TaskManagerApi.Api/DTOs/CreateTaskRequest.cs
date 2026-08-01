using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Api.DTOs;

/// <summary>
/// The shape clients must send to create a task. Only <c>Title</c> exists here -
/// there's no <c>id</c> or <c>createdAt</c> field to even tamper with.
/// </summary>
public class CreateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
}
