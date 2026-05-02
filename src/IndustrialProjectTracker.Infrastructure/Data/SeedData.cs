using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace IndustrialProjectTracker.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Projects.AnyAsync())
        {
            return;
        }

        var projects = new List<IndustrialProject>
        {
            new()
            {
                Code = "IPT-2026-001",
                Name = "Robot Cell Automation Upgrade",
                Client = "Incarlopsa",
                Site = "Production Line A",
                ProjectManager = "Alaa Masoud",
                Department = "Automation & Vision",
                Status = ProjectStatus.InProgress,
                Priority = ProjectPriority.Critical,
                StartDate = DateTime.Today.AddDays(-21),
                DueDate = DateTime.Today.AddDays(18),
                EstimatedBudget = 48500,
                Description = "Upgrade of PLC logic, safety interlocks, HMI screens and commissioning checklist.",
                Tasks =
                {
                    new ProjectTaskItem { Title = "Review electrical drawings", Owner = "Electrical Team", Status = ProjectTaskStatus.Done, Priority = ProjectPriority.High, DueDate = DateTime.Today.AddDays(-12) },
                    new ProjectTaskItem { Title = "Prepare PLC I/O list", Owner = "Automation Team", Status = ProjectTaskStatus.InProgress, Priority = ProjectPriority.Critical, DueDate = DateTime.Today.AddDays(2) },
                    new ProjectTaskItem { Title = "Factory acceptance test", Owner = "Project Manager", Status = ProjectTaskStatus.Todo, Priority = ProjectPriority.High, DueDate = DateTime.Today.AddDays(12) }
                },
                Milestones =
                {
                    new ProjectMilestone { Title = "Design freeze", TargetDate = DateTime.Today.AddDays(-5), IsReached = true },
                    new ProjectMilestone { Title = "FAT completed", TargetDate = DateTime.Today.AddDays(12), IsReached = false }
                },
                Risks =
                {
                    new ProjectRisk { Title = "Late delivery of safety relay modules", Level = RiskLevel.High, MitigationPlan = "Validate alternative references with approved suppliers." }
                },
                Notes =
                {
                    new ProjectNote { Author = "System", Body = "Kick-off completed. Main risk is component availability." }
                }
            },
            new()
            {
                Code = "IPT-2026-002",
                Name = "Vision Inspection Station",
                Client = "Starzen",
                Site = "Quality Area",
                ProjectManager = "Vision Team",
                Department = "Computer Vision",
                Status = ProjectStatus.Planned,
                Priority = ProjectPriority.High,
                StartDate = DateTime.Today.AddDays(4),
                DueDate = DateTime.Today.AddDays(35),
                EstimatedBudget = 32750,
                Description = "Industrial camera, illumination, defect detection workflow and operator dashboard.",
                Tasks =
                {
                    new ProjectTaskItem { Title = "Define camera position", Owner = "Vision Engineer", Status = ProjectTaskStatus.Todo, Priority = ProjectPriority.High, DueDate = DateTime.Today.AddDays(8) },
                    new ProjectTaskItem { Title = "Select lighting concept", Owner = "Electrical Purchasing", Status = ProjectTaskStatus.Todo, Priority = ProjectPriority.Medium, DueDate = DateTime.Today.AddDays(10) }
                },
                Milestones =
                {
                    new ProjectMilestone { Title = "Camera and lens selection", TargetDate = DateTime.Today.AddDays(10), IsReached = false }
                },
                Risks =
                {
                    new ProjectRisk { Title = "Unstable product reflection", Level = RiskLevel.Medium, MitigationPlan = "Test dome light and cross-polarized lighting." }
                }
            },
            new()
            {
                Code = "IPT-2026-003",
                Name = "Electrical Cabinet Standardization",
                Client = "Internal",
                Site = "Electrical Workshop",
                ProjectManager = "Workshop Lead",
                Department = "Electrical",
                Status = ProjectStatus.OnHold,
                Priority = ProjectPriority.Medium,
                StartDate = DateTime.Today.AddDays(-45),
                DueDate = DateTime.Today.AddDays(-3),
                EstimatedBudget = 11600,
                Description = "Standardize cabinet layout, labels, component references and documentation package.",
                Tasks =
                {
                    new ProjectTaskItem { Title = "Define cabinet template", Owner = "Electrical Team", Status = ProjectTaskStatus.Blocked, Priority = ProjectPriority.Medium, DueDate = DateTime.Today.AddDays(-10) }
                },
                Risks =
                {
                    new ProjectRisk { Title = "Template blocked by pending supplier validation", Level = RiskLevel.High, MitigationPlan = "Escalate supplier response and document alternatives." }
                }
            }
        };

        db.Projects.AddRange(projects);
        await db.SaveChangesAsync();
    }
}
