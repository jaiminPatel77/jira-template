namespace TaskFlow.Domain.Entities;

public sealed class Label
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;

    public Project Project { get; set; } = null!;
    public ICollection<IssueLabel> IssueLabels { get; set; } = [];
}
