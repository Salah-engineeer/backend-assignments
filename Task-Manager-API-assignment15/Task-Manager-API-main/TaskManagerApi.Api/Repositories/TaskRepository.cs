using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Api.Data;
using TaskManagerApi.Api.Models;
using TaskManagerApi.Api.Models.Entities;
using TaskManagerApi.Api.Repositories.Interfaces;

namespace TaskManagerApi.Api.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem> AddAsync(TaskItem task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        // task is already a tracked entity fetched via GetByIdAsync in this same
        // DbContext scope, and has already had its fields updated by the caller
        // (via AutoMapper) - so we only need to persist the change here.
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Tasks.FindAsync(id);
        if (existing == null) return false;

        _context.Tasks.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<(List<TaskItem> Items, int TotalCount)> GetFilteredAsync(TaskFilterParams filter)
    {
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

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
