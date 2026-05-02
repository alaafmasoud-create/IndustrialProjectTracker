using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using IndustrialProjectTracker.Core.Services;
using IndustrialProjectTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IndustrialProjectTracker.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _db;

    public ProjectRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<IndustrialProject>> GetAllAsync(string? search = null, ProjectStatus? status = null)
    {
        var query = _db.Projects
            .Include(project => project.Tasks)
            .Include(project => project.Risks)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalized = search.Trim().ToLower();
            query = query.Where(project =>
                project.Name.ToLower().Contains(normalized) ||
                project.Code.ToLower().Contains(normalized) ||
                project.Client.ToLower().Contains(normalized) ||
                project.Site.ToLower().Contains(normalized));
        }

        if (status.HasValue)
        {
            query = query.Where(project => project.Status == status.Value);
        }

        return await query
            .OrderByDescending(project => project.Priority)
            .ThenBy(project => project.DueDate)
            .ToListAsync();
    }

    public async Task<IndustrialProject?> GetByIdAsync(int id)
    {
        return await _db.Projects
            .Include(project => project.Tasks.OrderBy(task => task.DueDate))
            .Include(project => project.Milestones.OrderBy(milestone => milestone.TargetDate))
            .Include(project => project.Risks.OrderByDescending(risk => risk.Level))
            .Include(project => project.Notes.OrderByDescending(note => note.CreatedAtUtc))
            .FirstOrDefaultAsync(project => project.Id == id);
    }

    public async Task<ProjectMetrics> GetMetricsAsync(DateTime today)
    {
        var projects = await _db.Projects
            .Include(project => project.Tasks)
            .AsNoTracking()
            .ToListAsync();

        return new ProjectMetrics(
            TotalProjects: projects.Count,
            ActiveProjects: projects.Count(project => project.Status == ProjectStatus.InProgress),
            CompletedProjects: projects.Count(project => project.Status == ProjectStatus.Completed),
            DelayedProjects: projects.Count(project => project.IsDelayed(today)),
            OpenTasks: projects.Sum(project => project.Tasks.Count(task => task.Status != ProjectTaskStatus.Done)),
            EstimatedBudgetTotal: projects.Sum(project => project.EstimatedBudget));
    }

    public async Task AddAsync(IndustrialProject project)
    {
        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(IndustrialProject project)
    {
        _db.Projects.Update(project);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project is null)
        {
            return;
        }

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
    }

    public async Task AddTaskAsync(ProjectTaskItem task)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateTaskStatusAsync(int taskId, ProjectTaskStatus status)
    {
        var task = await _db.Tasks.FindAsync(taskId);
        if (task is null)
        {
            return;
        }

        task.Status = status;
        await _db.SaveChangesAsync();
    }

    public async Task AddNoteAsync(ProjectNote note)
    {
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();
    }
}
