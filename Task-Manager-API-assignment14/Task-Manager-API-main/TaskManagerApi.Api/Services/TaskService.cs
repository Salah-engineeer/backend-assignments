using AutoMapper;
using TaskManagerApi.Api.DTOs;
using TaskManagerApi.Api.Models;
using TaskManagerApi.Api.Models.Entities;
using TaskManagerApi.Api.Repositories.Interfaces;
using TaskManagerApi.Api.Services.Interfaces;

namespace TaskManagerApi.Api.Services;

public class TaskService : ITaskService
{
    // Temporary until real user accounts/auth exist (see AppDbContext seed data).
    private const int DefaultUserId = 1;

    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;

    public TaskService(ITaskRepository taskRepository, IMapper mapper)
    {
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<TaskItemDto> CreateTaskAsync(CreateTaskRequest request)
    {
        var task = _mapper.Map<TaskItem>(request);
        task.UserId = DefaultUserId;

        var created = await _taskRepository.AddAsync(task);
        return _mapper.Map<TaskItemDto>(created);
    }

    public async Task<TaskItemDto?> GetTaskByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        return task == null ? null : _mapper.Map<TaskItemDto>(task);
    }

    public async Task<TaskItemDto?> UpdateTaskAsync(int id, UpdateTaskRequest request)
    {
        var existing = await _taskRepository.GetByIdAsync(id);
        if (existing == null) return null;

        // AutoMapper's Map(source, destination) overload mutates the tracked
        // entity in place - only Title/IsCompleted get touched, since those
        // are the only properties UpdateTaskRequest has.
        _mapper.Map(request, existing);

        var updated = await _taskRepository.UpdateAsync(existing);
        return _mapper.Map<TaskItemDto>(updated);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        return await _taskRepository.DeleteAsync(id);
    }

    public async Task<PagedResult<TaskItemDto>> GetTasksAsync(TaskFilterParams filter)
    {
        var (items, totalCount) = await _taskRepository.GetFilteredAsync(filter);
        var dtoItems = _mapper.Map<List<TaskItemDto>>(items);
        return new PagedResult<TaskItemDto>(dtoItems, totalCount, filter.Page, filter.PageSize);
    }
}
