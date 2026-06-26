using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectTracker.Api.Infrastructure.RequestDtos.TaskItem;
using ProjectTracker.Core.Models;
using ProjectTracker.Core.Persistance;
using ProjectTracker.Core.Services;

namespace ProjectTracker.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId}/tasks")]
public class TaskItemController : ControllerBase
{
    private readonly TaskItmesService _service;
    private readonly AppDbContext _context;

    public TaskItemController(TaskItmesService service, AppDbContext context)
    {
        _context = context;
        _service = service;
    }

    // GET: api/projects/5/tasks
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks(int projectId)
    {
        return await _service.GetAllTasksForProjectAsync(projectId);
    }

    // GET: api/projects/5/tasks/3
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItem>> GetTask(int projectId, int id)
    {
        var task = await _service.GetTaskByIdAsync(projectId, id);

        if (task == null)
            return NotFound();

        return task;
    }

    // POST: api/projects/5/tasks
    [HttpPost]
    public async Task<ActionResult<TaskItem>> CreateTask(int projectId, TaskCreate model)
    {
        var task = new TaskItem
        {
            ProjectId = projectId,
            Title = model.Title,
            DueDate = model.DueDate,
            Priority = model.Priority,
            IsCompleted = false,
        };

        await _service.CreateTaskAsync(task, model.AssigneeIds);

        return CreatedAtAction(nameof(GetTask), new { projectId, id = task.Id }, task);
    }

    // PUT: api/projects/5/tasks/3
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int projectId, int id, TaskItem task)
    {
        if (id != task.Id || projectId != task.ProjectId)
            return BadRequest();

        await _service.UpdateTaskAsync(task);
        return NoContent();
    }

    // DELETE: api/projects/5/tasks/3
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int projectId, int id)
    {
        TaskItem task = await _service.DeleteTaskAsync(projectId, id);
        if (task == null)
            return Ok(task);

        return NoContent();
    }

    [HttpPut("{id}/assignees")]
    public async Task<IActionResult> SetAssignees(int projectId, int id, [FromBody] List<int> userIds)
    {
        TaskItem task = await _service.GetTaskByIdAsync(projectId, id);
        if (task == null)
        {
            return BadRequest(new { Message = "No such task" });
        }

        await _service.SetTaskAssigneesAsync(task, userIds);
        return NoContent();
    }
}
