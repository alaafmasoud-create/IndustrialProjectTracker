using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using IndustrialProjectTracker.Core.Services;

namespace IndustrialProjectTracker.Infrastructure.Repositories;

public interface IProjectRepository
{
    Task<List<IndustrialProject>> GetAllAsync(string? search = null, ProjectStatus? status = null);
    Task<IndustrialProject?> GetByIdAsync(int id);
    Task<ProjectMetrics> GetMetricsAsync(DateTime today);
    Task AddAsync(IndustrialProject project);
    Task UpdateAsync(IndustrialProject project);
    Task DeleteAsync(int id);
    Task AddTaskAsync(ProjectTaskItem task);
    Task UpdateTaskStatusAsync(int taskId, ProjectTaskStatus status);
    Task AddNoteAsync(ProjectNote note);
}
