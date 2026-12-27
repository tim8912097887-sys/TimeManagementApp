namespace TimeManagement.Api.Entities.Tasks;

public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; }
    public int? EstimatedDuration { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.PENDING;
    public DateTime? DeletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}