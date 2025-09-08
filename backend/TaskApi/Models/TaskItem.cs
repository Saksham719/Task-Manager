namespace TaskApi.Models;

public enum TaskStatus { Todo, InProgress, Done }

public class TaskItem
{
  public int Id { get; set; }
  public string Title { get; set; } = "";
  public string? Description { get; set; }
  public string? Category { get; set; }
  public string? Priority { get; set; } // Low/Medium/High
  public DateTime? DueDate { get; set; }
  public TaskStatus Status { get; set; } = TaskStatus.Todo;
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
