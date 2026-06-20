using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Interfaces;

public interface IProjectAuthorizationService
{
    Task EnsureProjectExistsAsync(Guid projectId, CancellationToken cancellationToken);

    Task<bool> IsProjectMemberAsync(Guid projectId, Guid userId, CancellationToken cancellationToken);

    Task<bool> HasProjectRoleAsync(
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken,
        params ProjectRole[] allowedRoles);

    Task EnsureCanViewProjectAsync(Guid projectId, CancellationToken cancellationToken);

    Task EnsureCanEditProjectAsync(Guid projectId, CancellationToken cancellationToken);

    Task EnsureCanManageMembersAsync(Guid projectId, CancellationToken cancellationToken);

    Task EnsureCanEditIssuesAsync(Guid projectId, CancellationToken cancellationToken);

    Task EnsureCanManageLabelDefinitionsAsync(Guid projectId, CancellationToken cancellationToken);

    Task EnsureCanAssignRemoveLabelsAsync(Guid projectId, CancellationToken cancellationToken);

    Task<ProjectMember> GetProjectMemberAsync(
        Guid projectId,
        Guid memberId,
        CancellationToken cancellationToken);

    void EnsureOwnerRoleIsNotRequested(ProjectRole projectRole);

    void EnsureOwnerMemberIsNotModified(ProjectMember member, ProjectRole requestedRole);

    void EnsureOwnerMemberIsNotRemoved(ProjectMember member);
}
