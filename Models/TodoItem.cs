using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models;

/// <summary>
/// Represents a task item managed by the API.
/// </summary>
public class TodoItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
