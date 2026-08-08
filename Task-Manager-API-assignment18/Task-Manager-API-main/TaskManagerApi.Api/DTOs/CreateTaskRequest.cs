namespace TaskManagerApi.Api.DTOs;

public class CreateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
}
