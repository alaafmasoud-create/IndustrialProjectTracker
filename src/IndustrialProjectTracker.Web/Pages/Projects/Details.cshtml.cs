using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using IndustrialProjectTracker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IndustrialProjectTracker.Web.Pages.Projects;

public class DetailsModel : PageModel
{
    private readonly IProjectRepository _projectRepository;

    public DetailsModel(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public IndustrialProject Project { get; private set; } = new();

    [BindProperty]
    public ProjectTaskItem NewTask { get; set; } = new();

    [BindProperty]
    public ProjectNote NewNote { get; set; } = new();

    public IEnumerable<ProjectTaskStatus> TaskStatusOptions => Enum.GetValues<ProjectTaskStatus>();
    public IEnumerable<ProjectPriority> PriorityOptions => Enum.GetValues<ProjectPriority>();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null)
        {
            return NotFound();
        }

        Project = project;
        return Page();
    }

    public async Task<IActionResult> OnPostAddTaskAsync(int id)
    {
        NewTask.IndustrialProjectId = id;
        await _projectRepository.AddTaskAsync(NewTask);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostTaskStatusAsync(int id, int taskId, ProjectTaskStatus status)
    {
        await _projectRepository.UpdateTaskStatusAsync(taskId, status);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostAddNoteAsync(int id)
    {
        if (!string.IsNullOrWhiteSpace(NewNote.Body))
        {
            NewNote.IndustrialProjectId = id;
            NewNote.CreatedAtUtc = DateTime.UtcNow;
            if (string.IsNullOrWhiteSpace(NewNote.Author))
            {
                NewNote.Author = "Project Team";
            }

            await _projectRepository.AddNoteAsync(NewNote);
        }

        return RedirectToPage(new { id });
    }
}
