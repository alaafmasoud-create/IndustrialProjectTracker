using IndustrialProjectTracker.Core.Enums;

namespace IndustrialProjectTracker.Core.Entities;

public class IndustrialProject
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string Site { get; set; } = string.Empty;
    public string ProjectManager { get; set; } = string.Empty;
    public string Department { get; set; } = "Automation";
    public ProjectStatus Status { get; set; } = ProjectStatus.Planned;
    public ProjectPriority Priority { get; set; } = ProjectPriority.Medium;
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime? DueDate { get; set; }
    public decimal EstimatedBudget { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<ProjectTaskItem> Tasks { get; set; } = new();
    public List<ProjectMilestone> Milestones { get; set; } = new();
    public List<ProjectRisk> Risks { get; set; } = new();
    public List<ProjectNote> Notes { get; set; } = new();

    public int ProgressPercent()
    {
        if (Tasks.Count == 0)
        {
            return Status == ProjectStatus.Completed ? 100 : 0;
        }

        var completed = Tasks.Count(task => task.Status == ProjectTaskStatus.Done);
        return (int)Math.Round((completed / (double)Tasks.Count) * 100);
    }

    public bool IsDelayed(DateTime today)
    {
        return DueDate.HasValue &&
               DueDate.Value.Date < today.Date &&
               Status is not ProjectStatus.Completed and not ProjectStatus.Cancelled;
    }
}
