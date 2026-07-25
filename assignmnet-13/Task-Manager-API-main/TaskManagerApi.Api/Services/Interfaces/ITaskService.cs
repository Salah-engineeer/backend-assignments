using TaskManagerApi.Api.Models;
using TaskManagerApi.Api.Models.Entities;

namespace TaskManagerApi.Api.Services.Interfaces;

public interface ITaskService
{
    Task<PagedResult<TaskItem>> GetTasksAsync(TaskFilterParams filter);
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<TaskItem> CreateTaskAsync(string title);
    Task<TaskItem?> UpdateTaskAsync(int id, string title, bool isCompleted);
    Task<bool> DeleteTaskAsync(int id);
}
