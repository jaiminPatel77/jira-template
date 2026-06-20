using TaskFlow.Application.DTOs.ProjectMembers;

namespace TaskFlow.Application.Interfaces;

public interface IProjectMemberService
{
    Task<IReadOnlyList<ProjectMemberDto>> GetMembersAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task<ProjectMemberDto> AddMemberAsync(
        Guid projectId,
        AddProjectMemberRequest request,
        CancellationToken cancellationToken);

    Task<ProjectMemberDto> UpdateMemberRoleAsync(
        Guid projectId,
        Guid memberId,
        UpdateProjectMemberRoleRequest request,
        CancellationToken cancellationToken);

    Task RemoveMemberAsync(
        Guid projectId,
        Guid memberId,
        CancellationToken cancellationToken);
}
