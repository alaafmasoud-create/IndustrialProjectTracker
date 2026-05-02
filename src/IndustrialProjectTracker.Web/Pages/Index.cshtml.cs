using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Services;
using IndustrialProjectTracker.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace IndustrialProjectTracker.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IProjectRepository _projectRepository;

    public IndexModel(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public ProjectMetrics Metrics { get; private set; } = new(0, 0, 0, 0, 0, 0);
    public List<IndustrialProject> Projects { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Metrics = await _projectRepository.GetMetricsAsync(DateTime.Today);
        Projects = await _projectRepository.GetAllAsync();
    }
}
