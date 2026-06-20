using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public sealed class IssueActivity
{
    public Guid Id { get; set; }
    public Guid IssueId { get; set; }
    public Guid UserId { get; set; }
    public IssueActivityAction Action { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime CreatedAt { get; set; }

    public Issue Issue { get; set; } = null!;
    public User User { get; set; } = null!;
}
