using TaskManagerApi.Api.DTOs;
using TaskManagerApi.Api.Models;

namespace TaskManagerApi.Api.Services.Interfaces;

public interface ITaskService
{
    Task<PagedResult<TaskItemDto>> GetTasksAsync(TaskFilterParams filter);
    Task<TaskItemDto?> GetTaskByIdAsync(int id);
    Task<TaskItemDto> CreateTaskAsync(CreateTaskRequest request);
    Task<TaskItemDto?> UpdateTaskAsync(int id, UpdateTaskRequest request);
    Task<bool> DeleteTaskAsync(int id);
}
