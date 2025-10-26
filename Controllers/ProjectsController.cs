using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using System; 
using MiniProjectManager.API.DTOs;

[Authorize] 
[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProjectsController(ApplicationDbContext context)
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

    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var userId = GetUserId();
        var projects = await _context.Projects
            .Where(p => p.UserId == userId)
            .OrderBy(p => p.CreationDate)
            .Select(p => new ProjectDto(p.Id, p.Title, p.Description, p.CreationDate))
            .ToListAsync();
        
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProjectById(Guid id)
    {
        var userId = GetUserId();

        var projectDetails = await _context.Projects
            .Where(p => p.Id == id && p.UserId == userId)
            .Select(p => new ProjectDetailsDto(
                p.Id,
                p.Title,
                p.Description,
                p.CreationDate,
                // This maps the child tasks into TaskDto objects
                p.Tasks.Select(t => new TaskDto(t.Id, t.Title, t.DueDate, t.IsCompleted)).ToList()
            ))
            .FirstOrDefaultAsync(); // Get the single result

        if (projectDetails == null)
        {
            return NotFound();
        }

        return Ok(projectDetails); 
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject(CreateProjectDto dto)
    {
        var userId = GetUserId();
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            UserId = userId,
            CreationDate = DateTime.UtcNow
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        
        var projectDto = new ProjectDto(project.Id, project.Title, project.Description, project.CreationDate);

        return CreatedAtAction(nameof(GetProjectById), new { id = project.Id }, projectDto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var userId = GetUserId();
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
        {
            return NotFound();
        }

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public record CreateProjectDto(
    [Required, StringLength(100, MinimumLength = 3)] string Title,
    [StringLength(500)] string? Description
);

public record ProjectDto(
    Guid Id,
    string Title,
    string? Description,
    DateTime CreationDate
);