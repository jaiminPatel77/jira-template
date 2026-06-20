using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public sealed class User
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Project> OwnedProjects { get; set; } = [];
    public ICollection<Issue> ReportedIssues { get; set; } = [];
    public ICollection<Issue> AssignedIssues { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<IssueActivity> Activities { get; set; } = [];
    public ICollection<ProjectMember> ProjectMembers { get; set; } = [];
}
