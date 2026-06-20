using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Exceptions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Services;

public sealed class ProjectAuthorizationService : IProjectAuthorizationService
{
    private readonly AppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public ProjectAuthorizationService(
        AppDbContext dbContext,
        ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task EnsureProjectExistsAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Projects
            .AsNoTracking()
            .AnyAsync(project => project.Id == projectId, cancellationToken);

        if (!exists)
        {
            throw new NotFoundAppException("Project not found.");
        }
    }

    public async Task<bool> IsProjectMemberAsync(
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (IsGlobalAdmin())
        {
            return true;
        }

        return await _dbContext.ProjectMembers
            .AsNoTracking()
            .AnyAsync(
                member => member.ProjectId == projectId && member.UserId == userId,
                cancellationToken);
    }

    public async Task<bool> HasProjectRoleAsync(
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken,
        params ProjectRole[] allowedRoles)
    {
        if (IsGlobalAdmin())
        {
            return true;
        }

        var membership = await GetMembershipAsync(projectId, userId, cancellationToken);
        return membership is not null && allowedRoles.Contains(membership.ProjectRole);
    }

    public async Task EnsureCanViewProjectAsync(Guid projectId, CancellationToken cancellationToken)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        if (IsGlobalAdmin())
        {
            return;
        }

        var userId = _currentUserService.GetCurrentUserId();
        var isMember = await IsProjectMemberAsync(projectId, userId, cancellationToken);

        if (!isMember)
        {
            throw new ForbiddenAppException("You do not have access to this project.");
        }
    }

    public async Task EnsureCanEditProjectAsync(Guid projectId, CancellationToken cancellationToken)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        if (IsGlobalAdmin())
        {
            return;
        }

        await EnsureProjectRoleAsync(
            projectId,
            [ProjectRole.Owner, ProjectRole.Manager],
            "You do not have permission to edit this project.",
            cancellationToken);
    }

    public async Task EnsureCanManageMembersAsync(Guid projectId, CancellationToken cancellationToken)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        if (IsGlobalAdmin())
        {
            return;
        }

        await EnsureProjectRoleAsync(
            projectId,
            [ProjectRole.Owner, ProjectRole.Manager],
            "You do not have permission to manage project members.",
            cancellationToken);
    }

    public async Task EnsureCanEditIssuesAsync(Guid projectId, CancellationToken cancellationToken)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        if (IsGlobalAdmin())
        {
            return;
        }

        await EnsureProjectRoleAsync(
            projectId,
            [ProjectRole.Owner, ProjectRole.Manager, ProjectRole.Developer, ProjectRole.Tester],
            "You do not have permission to edit issues in this project.",
            cancellationToken);
    }

    public async Task EnsureCanManageLabelDefinitionsAsync(Guid projectId, CancellationToken cancellationToken)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        if (IsGlobalAdmin())
        {
            return;
        }

        await EnsureProjectRoleAsync(
            projectId,
            [ProjectRole.Owner, ProjectRole.Manager],
            "You do not have permission to manage label definitions in this project.",
            cancellationToken);
    }

    public async Task EnsureCanAssignRemoveLabelsAsync(Guid projectId, CancellationToken cancellationToken)
    {
        await EnsureProjectExistsAsync(projectId, cancellationToken);

        if (IsGlobalAdmin())
        {
            return;
        }

        await EnsureProjectRoleAsync(
            projectId,
            [ProjectRole.Owner, ProjectRole.Manager, ProjectRole.Developer, ProjectRole.Tester],
            "You do not have permission to assign or remove labels on issues in this project.",
            cancellationToken);
    }

    public async Task<ProjectMember> GetProjectMemberAsync(
        Guid projectId,
        Guid memberId,
        CancellationToken cancellationToken)
    {
        var member = await _dbContext.ProjectMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                existingMember => existingMember.Id == memberId && existingMember.ProjectId == projectId,
                cancellationToken);

        if (member is null)
        {
            throw new NotFoundAppException("Project member not found.");
        }

        return member;
    }

    public void EnsureOwnerRoleIsNotRequested(ProjectRole projectRole)
    {
        if (projectRole == ProjectRole.Owner)
        {
            throw new BadRequestAppException("Project ownership cannot be assigned or transferred.");
        }
    }

    public void EnsureOwnerMemberIsNotModified(ProjectMember member, ProjectRole requestedRole)
    {
        if (member.ProjectRole == ProjectRole.Owner)
        {
            throw new BadRequestAppException("The project owner's role cannot be changed.");
        }

        EnsureOwnerRoleIsNotRequested(requestedRole);
    }

    public void EnsureOwnerMemberIsNotRemoved(ProjectMember member)
    {
        if (member.ProjectRole == ProjectRole.Owner)
        {
            throw new BadRequestAppException("The project owner cannot be removed.");
        }
    }

    private bool IsGlobalAdmin() =>
        _currentUserService.GetCurrentUserRole() == UserRole.Admin;

    private async Task EnsureProjectRoleAsync(
        Guid projectId,
        ProjectRole[] allowedRoles,
        string forbiddenMessage,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var membership = await GetMembershipAsync(projectId, userId, cancellationToken);

        if (membership is null || !allowedRoles.Contains(membership.ProjectRole))
        {
            throw new ForbiddenAppException(forbiddenMessage);
        }
    }

    private async Task<ProjectMember?> GetMembershipAsync(
        Guid projectId,
        Guid userId,
        CancellationToken cancellationToken) =>
        await _dbContext.ProjectMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                member => member.ProjectId == projectId && member.UserId == userId,
                cancellationToken);
}
