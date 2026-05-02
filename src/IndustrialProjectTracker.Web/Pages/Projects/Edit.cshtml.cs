using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using IndustrialProjectTracker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IndustrialProjectTracker.Web.Pages.Projects;

public class EditModel : PageModel
{
    private readonly IProjectRepository _projectRepository;

    public EditModel(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    [BindProperty]
    public IndustrialProject Project { get; set; } = new();

    public IEnumerable<ProjectStatus> StatusOptions => Enum.GetValues<ProjectStatus>();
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _projectRepository.UpdateAsync(Project);
        return RedirectToPage("Details", new { id = Project.Id });
    }
}
