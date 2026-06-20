using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.ProjectMembers;

public sealed class ProjectMemberDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public ProjectRole ProjectRole { get; set; }
    public DateTime JoinedAt { get; set; }
}

public sealed class AddProjectMemberRequest
{
    public string Email { get; set; } = string.Empty;
    public ProjectRole ProjectRole { get; set; }
}

public sealed class UpdateProjectMemberRoleRequest
{
    public ProjectRole ProjectRole { get; set; }
}
