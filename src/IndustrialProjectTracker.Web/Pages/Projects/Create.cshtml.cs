using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using IndustrialProjectTracker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IndustrialProjectTracker.Web.Pages.Projects;

public class CreateModel : PageModel
{
    private readonly IProjectRepository _projectRepository;

    public CreateModel(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    [BindProperty]
    public IndustrialProject Project { get; set; } = new()
    {
        StartDate = DateTime.Today,
        DueDate = DateTime.Today.AddDays(30)
    };

    public IEnumerable<ProjectStatus> StatusOptions => Enum.GetValues<ProjectStatus>();
    public IEnumerable<ProjectPriority> PriorityOptions => Enum.GetValues<ProjectPriority>();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Project.CreatedAtUtc = DateTime.UtcNow;
        await _projectRepository.AddAsync(Project);
        return RedirectToPage("Details", new { id = Project.Id });
    }
}
