namespace IndustrialProjectTracker.Core.Entities;

public class ProjectMilestone
{
    public int Id { get; set; }
    public int IndustrialProjectId { get; set; }
    public IndustrialProject? IndustrialProject { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime TargetDate { get; set; } = DateTime.Today;
    public bool IsReached { get; set; }
}
