using IndustrialProjectTracker.Core.Entities;
using IndustrialProjectTracker.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace IndustrialProjectTracker.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<IndustrialProject> Projects => Set<IndustrialProject>();
    public DbSet<ProjectTaskItem> Tasks => Set<ProjectTaskItem>();
    public DbSet<ProjectMilestone> Milestones => Set<ProjectMilestone>();
    public DbSet<ProjectRisk> Risks => Set<ProjectRisk>();
    public DbSet<ProjectNote> Notes => Set<ProjectNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IndustrialProject>(entity =>
        {
            entity.ToTable("Projects");
            entity.HasKey(project => project.Id);
            entity.Property(project => project.Code).HasMaxLength(30).IsRequired();
            entity.Property(project => project.Name).HasMaxLength(160).IsRequired();
            entity.Property(project => project.Client).HasMaxLength(120).IsRequired();
            entity.Property(project => project.Site).HasMaxLength(120);
            entity.Property(project => project.ProjectManager).HasMaxLength(120);
            entity.Property(project => project.Department).HasMaxLength(80);
            entity.Property(project => project.Description).HasMaxLength(2000);
            entity.Property(project => project.EstimatedBudget).HasColumnType("decimal(18,2)");

            entity.HasMany(project => project.Tasks)
                .WithOne(task => task.IndustrialProject)
                .HasForeignKey(task => task.IndustrialProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(project => project.Milestones)
                .WithOne(milestone => milestone.IndustrialProject)
                .HasForeignKey(milestone => milestone.IndustrialProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(project => project.Risks)
                .WithOne(risk => risk.IndustrialProject)
                .HasForeignKey(risk => risk.IndustrialProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(project => project.Notes)
                .WithOne(note => note.IndustrialProject)
                .HasForeignKey(note => note.IndustrialProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProjectTaskItem>(entity =>
        {
            entity.ToTable("ProjectTasks");
            entity.Property(task => task.Title).HasMaxLength(180).IsRequired();
            entity.Property(task => task.Owner).HasMaxLength(120);
            entity.Property(task => task.Notes).HasMaxLength(1000);
        });

        modelBuilder.Entity<ProjectMilestone>(entity =>
        {
            entity.ToTable("ProjectMilestones");
            entity.Property(milestone => milestone.Title).HasMaxLength(180).IsRequired();
        });

        modelBuilder.Entity<ProjectRisk>(entity =>
        {
            entity.ToTable("ProjectRisks");
            entity.Property(risk => risk.Title).HasMaxLength(180).IsRequired();
            entity.Property(risk => risk.MitigationPlan).HasMaxLength(1000);
        });

        modelBuilder.Entity<ProjectNote>(entity =>
        {
            entity.ToTable("ProjectNotes");
            entity.Property(note => note.Author).HasMaxLength(120);
            entity.Property(note => note.Body).HasMaxLength(2000).IsRequired();
        });
    }
}
