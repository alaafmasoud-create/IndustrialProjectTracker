using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using Xunit;

namespace IndustrialProjectTracker.Tests;

public class ProjectProgressTests
{
    [Fact]
    public void ProgressPercent_ReturnsZero_WhenProjectHasNoTasks()
    {
        var project = new IndustrialProject { Status = ProjectStatus.InProgress };

        Assert.Equal(0, project.ProgressPercent());
    }

    [Fact]
    public void ProgressPercent_ReturnsHundred_WhenProjectIsCompletedAndHasNoTasks()
    {
        var project = new IndustrialProject { Status = ProjectStatus.Completed };

        Assert.Equal(100, project.ProgressPercent());
    }

    [Fact]
    public void ProgressPercent_ReturnsCompletedTaskRatio()
    {
        var project = new IndustrialProject
        {
            Tasks =
            {
                new ProjectTaskItem { Status = ProjectTaskStatus.Done },
                new ProjectTaskItem { Status = ProjectTaskStatus.InProgress },
                new ProjectTaskItem { Status = ProjectTaskStatus.Done },
                new ProjectTaskItem { Status = ProjectTaskStatus.Todo }
            }
        };

        Assert.Equal(50, project.ProgressPercent());
    }

    [Fact]
    public void IsDelayed_ReturnsTrue_WhenDueDateIsPastAndProjectStillOpen()
    {
        var project = new IndustrialProject
        {
            Status = ProjectStatus.InProgress,
            DueDate = new DateTime(2026, 1, 1)
        };

        Assert.True(project.IsDelayed(new DateTime(2026, 1, 2)));
    }
}
