using IndustrialProjectTracker.Core.Enums;

namespace IndustrialProjectTracker.Core.Entities;

public class ProjectRisk
{
    public int Id { get; set; }
    public int IndustrialProjectId { get; set; }
    public IndustrialProject? IndustrialProject { get; set; }
    public string Title { get; set; } = string.Empty;
    public RiskLevel Level { get; set; } = RiskLevel.Medium;
    public string MitigationPlan { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
}
