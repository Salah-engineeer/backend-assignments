using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Api.DTOs;
using TaskManagerApi.Api.Models;
using TaskManagerApi.Api.Services.Interfaces;

namespace TaskManagerApi.Api.Controllers;

/// <summary>
/// Manages tasks: create, read, update, delete, and query with search/sort/pagination.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TaskController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TaskController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Gets a paginated, filterable, sortable list of tasks.
    /// </summary>
    /// <param name="filter">
    /// Query options: <c>search</c> (title contains, case-insensitive), <c>isCompleted</c>,
    /// <c>sortBy</c> (id, title, or createdAt), <c>createdAfter</c>, <c>createdBefore</c>,
    /// <c>page</c> (default 1), and <c>pageSize</c> (default 10, max 100).
    /// </param>
    /// <response code="200">Returns the matching page of tasks along with paging metadata.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] TaskFilterParams filter)
    {
        var result = await _taskService.GetTasksAsync(filter);
        return Ok(result);
    }

    /// <summary>
    /// Gets a single task by its id.
    /// </summary>
    /// <param name="id">The id of the task to retrieve.</param>
    /// <response code="200">The task was found and is returned.</response>
    /// <response code="404">No task exists with the given id.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    /// <summary>
    /// Creates a new task.
    /// </summary>
    /// <param name="request">Only <c>title</c> is accepted; the server assigns <c>id</c> and <c>createdAt</c>.</param>
    /// <response code="201">The task was created. The Location header points to the new resource.</response>
    /// <response code="400">The request body was missing or failed validation.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var created = await _taskService.CreateTaskAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Updates an existing task's title and completion status.
    /// </summary>
    /// <param name="id">The id of the task to update.</param>
    /// <param name="request">The new title and completion status for the task.</param>
    /// <response code="200">The task was updated and the updated task is returned.</response>
    /// <response code="400">The request body was missing or failed validation.</response>
    /// <response code="404">No task exists with the given id.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var updated = await _taskService.UpdateTaskAsync(id, request);
        if (updated == null) return NotFound();

        return Ok(updated);
    }

    /// <summary>
    /// Deletes a task.
    /// </summary>
    /// <param name="id">The id of the task to delete.</param>
    /// <response code="204">The task was deleted.</response>
    /// <response code="404">No task exists with the given id.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _taskService.DeleteTaskAsync(id);
        if (!deleted) return NotFound();

        return NoContent();
    }
}
