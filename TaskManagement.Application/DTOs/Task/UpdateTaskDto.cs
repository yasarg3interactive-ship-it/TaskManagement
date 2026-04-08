using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Task;

public class UpdateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskState Status { get; set; }
    public int? AssignedToId { get; set; }
}
