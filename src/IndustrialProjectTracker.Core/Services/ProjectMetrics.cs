namespace IndustrialProjectTracker.Core.Services;

public sealed record ProjectMetrics(
    int TotalProjects,
    int ActiveProjects,
    int CompletedProjects,
    int DelayedProjects,
    int OpenTasks,
    decimal EstimatedBudgetTotal);
