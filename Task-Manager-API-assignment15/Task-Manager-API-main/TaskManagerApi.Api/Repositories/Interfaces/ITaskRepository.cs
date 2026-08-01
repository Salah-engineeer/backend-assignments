using TaskManagerApi.Api.Models;
using TaskManagerApi.Api.Models.Entities;

namespace TaskManagerApi.Api.Repositories.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem> AddAsync(TaskItem task);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Returns a filtered, sorted, paginated slice of tasks plus the total
    /// count of matching rows (before paging). All filtering/sorting/paging
    /// happens in SQL - rows are never loaded into memory to be filtered there.
    /// </summary>
    Task<(List<TaskItem> Items, int TotalCount)> GetFilteredAsync(TaskFilterParams filter);
}
