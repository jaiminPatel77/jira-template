using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Infrastructure.Data;

public static class SeedData
{
    private static readonly PasswordHasher<User> PasswordHasher = new();

    public static string HashPassword(string password) =>
        PasswordHasher.HashPassword(new User(), password);

    public static void Configure(ModelBuilder modelBuilder)
    {
        var seedAt = SeedIds.SeedTimestamp;

        modelBuilder.Entity<User>().HasData(
            CreateUser(SeedIds.AdminUserId, "Admin User", "admin@taskflow.local", UserRole.Admin,
                "AQAAAAIAAYagAAAAEN8irPPx6XbgyDO18xIoQq9tE/09+EBSwuZTnIqkJDl4jEQ6OF8mSeDnKm1JyvzgXg==", seedAt),
            CreateUser(SeedIds.ManagerUserId, "Project Manager", "manager@taskflow.local", UserRole.ProjectManager,
                "AQAAAAIAAYagAAAAEFxgX6qJh68+vpZREoLy5/qAgqlcoFWFteawOJU4RAWmHbOd8/MdoerApXgBa/F2JQ==", seedAt),
            CreateUser(SeedIds.DeveloperUserId, "Developer User", "developer@taskflow.local", UserRole.Developer,
                "AQAAAAIAAYagAAAAEHmEBAKSxHJUv/aDk/e/5nSLCrzADC2UuSyGwpWmxQQ1bbbho1P9+sXVnO2F2sfjDQ==", seedAt),
            CreateUser(SeedIds.TesterUserId, "Tester User", "tester@taskflow.local", UserRole.Tester,
                "AQAAAAIAAYagAAAAEFJ4jIoXdsbvBA4pyRYk0ab98XxsCERkagjQEPmWKNaFpaM+FNQVwYNoVdb1/JZ4eg==", seedAt),
            CreateUser(SeedIds.ViewerUserId, "Viewer User", "viewer@taskflow.local", UserRole.Viewer,
                "AQAAAAIAAYagAAAAELvXAZviT+q02HxJcu1lleiMCP2MOjx+BDk8RBCUknY+t2zx7zi2l3N4UIZjV+nNmA==", seedAt));

        modelBuilder.Entity<Project>().HasData(
            new Project
            {
                Id = SeedIds.CrmProjectId,
                Name = "CRM Project",
                Key = "CRM",
                Description = "Customer relationship management platform for TaskFlow demo data.",
                OwnerUserId = SeedIds.AdminUserId,
                CreatedAt = seedAt,
                UpdatedAt = seedAt,
                IsArchived = false
            });

        modelBuilder.Entity<ProjectMember>().HasData(
            CreateMember(SeedIds.AdminMemberId, SeedIds.CrmProjectId, SeedIds.AdminUserId, ProjectRole.Owner, seedAt),
            CreateMember(SeedIds.ManagerMemberId, SeedIds.CrmProjectId, SeedIds.ManagerUserId, ProjectRole.Manager, seedAt),
            CreateMember(SeedIds.DeveloperMemberId, SeedIds.CrmProjectId, SeedIds.DeveloperUserId, ProjectRole.Developer, seedAt),
            CreateMember(SeedIds.TesterMemberId, SeedIds.CrmProjectId, SeedIds.TesterUserId, ProjectRole.Tester, seedAt),
            CreateMember(SeedIds.ViewerMemberId, SeedIds.CrmProjectId, SeedIds.ViewerUserId, ProjectRole.Viewer, seedAt));

        modelBuilder.Entity<Label>().HasData(
            CreateLabel(SeedIds.FrontendLabelId, SeedIds.CrmProjectId, "Frontend", "#2563EB"),
            CreateLabel(SeedIds.BackendLabelId, SeedIds.CrmProjectId, "Backend", "#7C3AED"),
            CreateLabel(SeedIds.BugLabelId, SeedIds.CrmProjectId, "Bug", "#DC2626"),
            CreateLabel(SeedIds.UrgentLabelId, SeedIds.CrmProjectId, "Urgent", "#EA580C"),
            CreateLabel(SeedIds.UiLabelId, SeedIds.CrmProjectId, "UI", "#0891B2"));

        modelBuilder.Entity<Issue>().HasData(
            CreateIssue(
                SeedIds.Issue1Id, 1, "CRM-1", "Setup authentication",
                IssueStatus.Done, IssuePriority.High, IssueType.Task,
                SeedIds.AdminUserId, SeedIds.DeveloperUserId, 5, rankOrder: 0,
                seedAt, completedAt: seedAt.AddDays(14)),
            CreateIssue(
                SeedIds.Issue2Id, 2, "CRM-2", "Create dashboard UI",
                IssueStatus.InProgress, IssuePriority.Medium, IssueType.Story,
                SeedIds.ManagerUserId, SeedIds.DeveloperUserId, 8, rankOrder: 0,
                seedAt),
            CreateIssue(
                SeedIds.Issue3Id, 3, "CRM-3", "Build Kanban board",
                IssueStatus.Todo, IssuePriority.High, IssueType.Story,
                SeedIds.ManagerUserId, SeedIds.DeveloperUserId, 13, rankOrder: 0,
                seedAt),
            CreateIssue(
                SeedIds.Issue4Id, 4, "CRM-4", "Add drag and drop",
                IssueStatus.Review, IssuePriority.Medium, IssueType.Task,
                SeedIds.DeveloperUserId, SeedIds.DeveloperUserId, 5, rankOrder: 0,
                seedAt),
            CreateIssue(
                SeedIds.Issue5Id, 5, "CRM-5", "Implement comments",
                IssueStatus.Testing, IssuePriority.Medium, IssueType.Task,
                SeedIds.DeveloperUserId, SeedIds.TesterUserId, 3, rankOrder: 0,
                seedAt),
            CreateIssue(
                SeedIds.Issue6Id, 6, "CRM-6", "Fix login validation bug",
                IssueStatus.Backlog, IssuePriority.Critical, IssueType.Bug,
                SeedIds.TesterUserId, SeedIds.DeveloperUserId, 2, rankOrder: 0,
                seedAt),
            CreateIssue(
                SeedIds.Issue7Id, 7, "CRM-7", "Add project member page",
                IssueStatus.Todo, IssuePriority.Medium, IssueType.Task,
                SeedIds.ManagerUserId, SeedIds.DeveloperUserId, 5, rankOrder: 1,
                seedAt));
    }

    private static User CreateUser(
        Guid id,
        string fullName,
        string email,
        UserRole role,
        string passwordHash,
        DateTime seedAt) =>
        new()
        {
            Id = id,
            FullName = fullName,
            Email = email,
            PasswordHash = passwordHash,
            Role = role,
            AvatarUrl = null,
            CreatedAt = seedAt,
            UpdatedAt = seedAt
        };

    private static ProjectMember CreateMember(
        Guid id,
        Guid projectId,
        Guid userId,
        ProjectRole projectRole,
        DateTime joinedAt) =>
        new()
        {
            Id = id,
            ProjectId = projectId,
            UserId = userId,
            ProjectRole = projectRole,
            JoinedAt = joinedAt
        };

    private static Label CreateLabel(Guid id, Guid projectId, string name, string color) =>
        new()
        {
            Id = id,
            ProjectId = projectId,
            Name = name,
            Color = color
        };

    private static Issue CreateIssue(
        Guid id,
        int issueNumber,
        string issueKey,
        string title,
        IssueStatus status,
        IssuePriority priority,
        IssueType type,
        Guid reporterUserId,
        Guid assigneeUserId,
        int storyPoints,
        int rankOrder,
        DateTime seedAt,
        DateTime? completedAt = null) =>
        new()
        {
            Id = id,
            ProjectId = SeedIds.CrmProjectId,
            IssueNumber = issueNumber,
            IssueKey = issueKey,
            Title = title,
            Description = $"{title} — seeded demo issue for the CRM project.",
            Status = status,
            Priority = priority,
            Type = type,
            ReporterUserId = reporterUserId,
            AssigneeUserId = assigneeUserId,
            StoryPoints = storyPoints,
            DueDate = null,
            RankOrder = rankOrder,
            CreatedAt = seedAt,
            UpdatedAt = seedAt,
            CompletedAt = completedAt
        };
}
