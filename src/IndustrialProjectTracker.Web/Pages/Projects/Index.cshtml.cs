using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using IndustrialProjectTracker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IndustrialProjectTracker.Web.Pages.Projects;

public class IndexModel : PageModel
{
    private readonly IProjectRepository _projectRepository;

    public IndexModel(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public ProjectStatus? Status { get; set; }

    public List<IndustrialProject> Projects { get; private set; } = new();
    public IEnumerable<ProjectStatus> StatusOptions => Enum.GetValues<ProjectStatus>();

    public async Task OnGetAsync()
    {
        Projects = await _projectRepository.GetAllAsync(Search, Status);
    }
}
