using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public sealed class Issue
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public int IssueNumber { get; set; }
    public string IssueKey { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueStatus Status { get; set; }
    public IssuePriority Priority { get; set; }
    public IssueType Type { get; set; }
    public Guid ReporterUserId { get; set; }
    public Guid? AssigneeUserId { get; set; }
    public int? StoryPoints { get; set; }
    public DateTime? DueDate { get; set; }
    public int RankOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Project Project { get; set; } = null!;
    public User ReporterUser { get; set; } = null!;
    public User? AssigneeUser { get; set; }
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<IssueActivity> Activities { get; set; } = [];
    public ICollection<IssueLabel> IssueLabels { get; set; } = [];
}
