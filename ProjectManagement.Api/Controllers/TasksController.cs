using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Api.Data;
using ProjectManagement.Api.DTOs;
using ProjectManagement.Api.Models;

namespace ProjectManagement.Api.Controllers
{
  [ApiController]
  [Route("api/[Controller]")]
  public class TaskController : ControllerBase
  {
    private readonly AppDbContext _context;

    public TaskController(AppDbContext context)
    {
      _context = context;
    }
    [HttpPost]
public async Task<IActionResult> CreateTask(CreateTaskDto dto)
{
    var projectExists = await _context.Projects.AnyAsync(p => p.Id == dto.ProjectId);

    if (!projectExists)
        return BadRequest("Project does not exist");

    if (dto.AssignedTo != null)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == dto.AssignedTo);

        if (!userExists)
            return BadRequest("Assigned user does not exist");
    }

    var task = new TaskItem
    {
        Title = dto.Title,
        Description = dto.Description,
        ProjectId = dto.ProjectId,
        AssignedTo = dto.AssignedTo,
        Priority = dto.Priority,
        Status = "todo"
    };

    _context.Tasks.Add(task);
    await _context.SaveChangesAsync();

    return Ok(new TaskDto
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Priority = task.Priority,
        ProjectId = task.ProjectId,
        AssignedTo = task.AssignedTo
    });
}
[HttpGet]
public async Task<IActionResult> GetTasks()
{
    var tasks = await _context.Tasks
        .Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            ProjectId = t.ProjectId,
            AssignedTo = t.AssignedTo
        })
        .ToListAsync();

    return Ok(tasks);
}
[HttpGet("project/{projectId}")]
public async Task<IActionResult> GetTasksByProject(int projectId)
{
    var tasks = await _context.Tasks
        .Where(t => t.ProjectId == projectId)
        .Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Priority = t.Priority,
            ProjectId = t.ProjectId,
            AssignedTo = t.AssignedTo
        })
        .ToListAsync();

    return Ok(tasks);
}
[HttpPut("{id}")]
public async Task<IActionResult> UpdateTask(int id, UpdateTaskDto dto)
{
    var task = await _context.Tasks.FindAsync(id);

    if (task == null)
        return NotFound();

    task.Title = dto.Title;
    task.Description = dto.Description;
    task.Priority = dto.Priority;

    await _context.SaveChangesAsync();

    return Ok(new TaskDto
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Priority = task.Priority,
        ProjectId = task.ProjectId,
        AssignedTo = task.AssignedTo
    });
}
[HttpPut("{id}/status")]
public async Task<IActionResult> UpdateTaskStatus(int id, string status)
{
    var task = await _context.Tasks.FindAsync(id);

    if (task == null)
        return NotFound();

    var allowedStatuses = new[] { "todo", "in-progress", "done" };

    status = status.ToLower();

    if (!allowedStatuses.Contains(status))
        return BadRequest("Invalid status");

    task.Status = status;

    await _context.SaveChangesAsync();

    return Ok(new TaskDto
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Priority = task.Priority,
        ProjectId = task.ProjectId,
        AssignedTo = task.AssignedTo
    });
}
[HttpPut("{id}/assign")]
public async Task<IActionResult> AssignTask(int id, int userId)
{
    var task = await _context.Tasks.FindAsync(id);

    if (task == null)
        return NotFound();

    var userExists = await _context.Users.AnyAsync(u => u.Id == userId);

    if (!userExists)
        return BadRequest("User does not exist");

    task.AssignedTo = userId;

    await _context.SaveChangesAsync();

    return Ok(new TaskDto
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Priority = task.Priority,
        ProjectId = task.ProjectId,
        AssignedTo = task.AssignedTo
    });
}
[HttpGet("analytics/status-count")]
public async Task<IActionResult> GetTaskStatusCount()
{
    var todo = await _context.Tasks.CountAsync(t => t.Status == "todo");
    var inProgress = await _context.Tasks.CountAsync(t => t.Status == "in-progress");
    var done = await _context.Tasks.CountAsync(t => t.Status == "done");

    return Ok(new
    {
        Todo = todo,
        InProgress = inProgress,
        Done = done
    });
}
[HttpGet("analytics/project-count")]
public async Task<IActionResult> GetTaskCountByProject()
{
    var data = await _context.Tasks
        .GroupBy(t => t.ProjectId)
        .Select(g => new
        {
            ProjectId = g.Key,
            TaskCount = g.Count()
        })
        .ToListAsync();

    return Ok(data);
}
[HttpGet("analytics/dashboard-summary")]
public async Task<IActionResult> GetDashboardSummary()
{
    var todo = await _context.Tasks.CountAsync(t => t.Status == "todo");
    var inProgress = await _context.Tasks.CountAsync(t => t.Status == "in-progress");
    var done = await _context.Tasks.CountAsync(t => t.Status == "done");

    var projectTaskCounts = await _context.Tasks
        .GroupBy(t => t.ProjectId)
        .Select(g => new
        {
            ProjectId = g.Key,
            TaskCount = g.Count()
        })
        .ToListAsync();

    return Ok(new
    {
        StatusSummary = new
        {
            Todo = todo,
            InProgress = inProgress,
            Done = done
        },
        ProjectSummary = projectTaskCounts
    });
}
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteTask(int id)
{
    var task = await _context.Tasks.FindAsync(id);

    if (task == null)
    {
        return NotFound("Task not found");
    }

    _context.Tasks.Remove(task);
    await _context.SaveChangesAsync();

    return Ok("Task deleted successfully");
}
  }
}