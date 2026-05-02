namespace IndustrialProjectTracker.Core.Entities;

public class ProjectNote
{
    public int Id { get; set; }
    public int IndustrialProjectId { get; set; }
    public IndustrialProject? IndustrialProject { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string Author { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
}
