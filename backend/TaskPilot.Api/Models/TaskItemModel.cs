namespace TaskPilot.Api.Models;
using TaskPilot.Api.Enums;
public class TaskItemModel
{
    public int Id {get; set;}
    public string Title{ get;set ;} = string.Empty;
    public string? Description {get;set ;}
    public DateTime? DueDate {get;set ;}

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public TaskItemStatus Status { get; set; } = TaskItemStatus.ToDo;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

}
