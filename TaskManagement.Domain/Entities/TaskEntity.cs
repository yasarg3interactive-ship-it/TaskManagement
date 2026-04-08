using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities;

public class TaskEntity : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskState Status { get; set; } = TaskState.Pending;
    
    public int CreatedById { get; set; }
    public int? AssignedToId { get; set; }

    public Company Company { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public User? AssignedToUser { get; set; }
}
