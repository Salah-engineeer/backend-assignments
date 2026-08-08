using TaskManagerApi.Api.Models;
using TaskManagerApi.Api.Models.Entities;

namespace TaskManagerApi.Api.Repositories.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem> AddAsync(TaskItem task);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(int id);
    Task<(List<TaskItem> Items, int TotalCount)> GetFilteredAsync(TaskFilterParams filter);
}
