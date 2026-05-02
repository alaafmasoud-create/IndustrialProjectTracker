using IndustrialProjectTracker.Core.Enums;

namespace IndustrialProjectTracker.Core.Entities;

public class ProjectTaskItem
{
    public int Id { get; set; }
    public int IndustrialProjectId { get; set; }
    public IndustrialProject? IndustrialProject { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.Todo;
    public ProjectPriority Priority { get; set; } = ProjectPriority.Medium;
    public DateTime? DueDate { get; set; }
    public string Notes { get; set; } = string.Empty;
}
