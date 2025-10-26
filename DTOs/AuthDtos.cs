using System.ComponentModel.DataAnnotations;
using System; 

namespace MiniProjectManager.API.DTOs
{

    public record RegisterDto([Required] string Username, [Required] string Password);
    public record LoginDto([Required] string Username, [Required] string Password);

    public record AuthResponseDto(string token, string username);
}

public record TaskDto(
    Guid Id,
    string Title,
    DateTime? DueDate,
    bool IsCompleted
);

public record ProjectDetailsDto(
    Guid Id,
    string Title,
    string? Description,
    DateTime CreationDate,
    List<TaskDto> Tasks 
);