namespace ConsoleTodoFlow.Models;

public sealed class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Project { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public bool Done { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DoneAt { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Tags { get; set; }
    public string? Description { get; set; }
}

public enum Priority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Critical = 3
}
