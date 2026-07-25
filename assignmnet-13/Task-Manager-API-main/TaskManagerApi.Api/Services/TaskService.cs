using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Api.Data;
using TaskManagerApi.Api.Models;
using TaskManagerApi.Api.Models.Entities;
using TaskManagerApi.Api.Services.Interfaces;

namespace TaskManagerApi.Api.Services;

public class TaskService : ITaskService
{
    // Temporary until real user accounts/auth exist (see AppDbContext seed data).
    private const int DefaultUserId = 1;

    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem> CreateTaskAsync(string title)
    {
        var task = new TaskItem
        {
            Title = title,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            UserId = DefaultUserId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    public async Task<TaskItem?> UpdateTaskAsync(int id, string title, bool isCompleted)
    {
        var existing = await _context.Tasks.FindAsync(id);
        if (existing == null) return null;

        existing.Title = title;
        existing.IsCompleted = isCompleted;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var existing = await _context.Tasks.FindAsync(id);
        if (existing == null) return false;

        _context.Tasks.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<PagedResult<TaskItem>> GetTasksAsync(TaskFilterParams filter)
    {
        // IQueryable: nothing hits the database until ToListAsync/CountAsync below,
        // so filtering/sorting/paging all happen in SQL, not in application memory.
        IQueryable<TaskItem> query = _context.Tasks.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(search));
        }
        if (filter.IsCompleted.HasValue)
        {
            query = query.Where(t => t.IsCompleted == filter.IsCompleted.Value);
        }
        if (filter.CreatedAfter.HasValue)
        {
            query = query.Where(t => t.CreatedAt > filter.CreatedAfter.Value);
        }
        if (filter.CreatedBefore.HasValue)
        {
            query = query.Where(t => t.CreatedAt < filter.CreatedBefore.Value);
        }

        query = (filter.SortBy?.ToLower()) switch
        {
            "title" => query.OrderBy(t => t.Title),
            "createdat" => query.OrderBy(t => t.CreatedAt),
            _ => query.OrderBy(t => t.Id),
        };

        // Count against the filtered query, before paging - still just one SQL COUNT,
        // not a full row fetch.
        var totalCount = await query.CountAsync();

        var pagedData = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<TaskItem>(pagedData, totalCount, filter.Page, filter.PageSize);
    }
}
