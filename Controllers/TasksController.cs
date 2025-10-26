using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MiniProjectManager.API.DTOs;

[Authorize]
[ApiController]
[Route("api")]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TasksController(ApplicationDbContext context)
    {
        _context = context;
    }

    private Guid GetUserId()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Guid userId;

        if (!Guid.TryParse(userIdString, out userId))
        {
            throw new UnauthorizedAccessException("Invalid or missing User ID claim in token.");
        }

        return userId;
    }
    [HttpPost("projects/{projectId}/tasks")]
public async Task<IActionResult> CreateTask(Guid projectId, CreateTaskDto dto)
{
    var userId = GetUserId();
    var project = await _context.Projects
        .FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId);
    
    if (project == null)
    {
        return NotFound("Project not found.");
    }

    var task = new TaskItem
    {
        Id = Guid.NewGuid(),
        Title = dto.Title,
        DueDate = dto.DueDate,
        IsCompleted = false,
        ProjectId = projectId
    };

    _context.Tasks.Add(task);
    await _context.SaveChangesAsync();

    // --- THIS IS THE FIX ---
    // Create a 'TaskDto' from your new 'task' entity and return that.
    var taskDto = new TaskDto(task.Id, task.Title, task.DueDate, task.IsCompleted);

    return Ok(taskDto); 
}

    [HttpPut("tasks/{taskId}")]
    public async Task<IActionResult> UpdateTask(Guid taskId, UpdateTaskDto dto)
    {
        var userId = GetUserId();
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null)
        {
            return NotFound();
        }

        if (task.Project.UserId != userId)
        {
            return Forbid();
        }

        task.Title = dto.Title;
        task.DueDate = dto.DueDate;
        task.IsCompleted = dto.IsCompleted;

        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("tasks/{taskId}")]
    public async Task<IActionResult> DeleteTask(Guid taskId)
    {
        var userId = GetUserId();
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId);

        if (task == null)
        {
            return NotFound();
        }

        if (task.Project.UserId != userId)
        {
            return Forbid();
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public record CreateTaskDto(
    [Required] string Title,
    DateTime? DueDate
);

public record UpdateTaskDto(
    [Required] string Title,
    DateTime? DueDate,
    bool IsCompleted
);