using IndustrialProjectTracker.Core.Enums;
using IndustrialProjectTracker.Infrastructure.Data;
using IndustrialProjectTracker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);
var databasePath = Path.Combine(dataDirectory, "industrial-projects.db");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));

builder.Services.AddScoped<IProjectRepository, ProjectRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await SeedData.InitializeAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

app.MapGet("/api/projects", async (IProjectRepository repo) =>
{
    var projects = await repo.GetAllAsync();
    return Results.Ok(projects.Select(project => new
    {
        project.Id,
        project.Code,
        project.Name,
        project.Client,
        project.Site,
        Status = project.Status.ToString(),
        Priority = project.Priority.ToString(),
        project.DueDate,
        Progress = project.ProgressPercent(),
        OpenTasks = project.Tasks.Count(task => task.Status != ProjectTaskStatus.Done)
    }));
});

app.MapGet("/api/projects/{id:int}", async (int id, IProjectRepository repo) =>
{
    var project = await repo.GetByIdAsync(id);
    return project is null ? Results.NotFound() : Results.Ok(new
    {
        project.Id,
        project.Code,
        project.Name,
        project.Client,
        project.Site,
        project.ProjectManager,
        Status = project.Status.ToString(),
        Priority = project.Priority.ToString(),
        Progress = project.ProgressPercent(),
        Tasks = project.Tasks.Select(task => new
        {
            task.Id,
            task.Title,
            task.Owner,
            Status = task.Status.ToString(),
            Priority = task.Priority.ToString(),
            task.DueDate
        })
    });
});

app.Run();
