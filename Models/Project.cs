using System.ComponentModel.DataAnnotations;

public class Project
{
    public Guid Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; }

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreationDate { get; set; } = DateTime.UtcNow;

    // Foreign key for User
    public Guid UserId { get; set; }
    public User User { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}