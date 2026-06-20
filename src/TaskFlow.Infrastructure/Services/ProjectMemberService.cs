using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.DTOs.ProjectMembers;
using TaskFlow.Application.Exceptions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Services;

public sealed class ProjectMemberService : IProjectMemberService
{
    private readonly AppDbContext _dbContext;
    private readonly IProjectAuthorizationService _projectAuthorizationService;

    public ProjectMemberService(
        AppDbContext dbContext,
        IProjectAuthorizationService projectAuthorizationService)
    {
        _dbContext = dbContext;
        _projectAuthorizationService = projectAuthorizationService;
    }

    public async Task<IReadOnlyList<ProjectMemberDto>> GetMembersAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanViewProjectAsync(projectId, cancellationToken);

        var members = await _dbContext.ProjectMembers
            .AsNoTracking()
            .Include(member => member.User)
            .Where(member => member.ProjectId == projectId)
            .OrderBy(member => member.ProjectRole)
            .ThenBy(member => member.User.FullName)
            .ToListAsync(cancellationToken);

        return members.Select(MapToDto).ToList();
    }

    public async Task<ProjectMemberDto> AddMemberAsync(
        Guid projectId,
        AddProjectMemberRequest request,
        CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanManageMembersAsync(projectId, cancellationToken);
        _projectAuthorizationService.EnsureOwnerRoleIsNotRequested(request.ProjectRole);

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(existingUser => existingUser.Email == normalizedEmail, cancellationToken);

        if (user is null)
        {
            throw new NotFoundAppException("No user found with that email — they must register first.");
        }

        var alreadyMember = await _dbContext.ProjectMembers
            .AnyAsync(
                member => member.ProjectId == projectId && member.UserId == user.Id,
                cancellationToken);

        if (alreadyMember)
        {
            throw new ConflictAppException("This user is already a member of the project.");
        }

        var member = new ProjectMember
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            UserId = user.Id,
            ProjectRole = request.ProjectRole,
            JoinedAt = DateTime.UtcNow
        };

        _dbContext.ProjectMembers.Add(member);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ProjectMemberDto
        {
            Id = member.Id,
            ProjectId = member.ProjectId,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            AvatarUrl = user.AvatarUrl,
            ProjectRole = member.ProjectRole,
            JoinedAt = member.JoinedAt
        };
    }

    public async Task<ProjectMemberDto> UpdateMemberRoleAsync(
        Guid projectId,
        Guid memberId,
        UpdateProjectMemberRoleRequest request,
        CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanManageMembersAsync(projectId, cancellationToken);
        _projectAuthorizationService.EnsureOwnerRoleIsNotRequested(request.ProjectRole);

        var member = await _dbContext.ProjectMembers
            .Include(existingMember => existingMember.User)
            .FirstOrDefaultAsync(
                existingMember => existingMember.Id == memberId && existingMember.ProjectId == projectId,
                cancellationToken);

        if (member is null)
        {
            throw new NotFoundAppException("Project member not found.");
        }

        _projectAuthorizationService.EnsureOwnerMemberIsNotModified(member, request.ProjectRole);

        member.ProjectRole = request.ProjectRole;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(member);
    }

    public async Task RemoveMemberAsync(
        Guid projectId,
        Guid memberId,
        CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanManageMembersAsync(projectId, cancellationToken);

        var member = await _dbContext.ProjectMembers
            .FirstOrDefaultAsync(
                existingMember => existingMember.Id == memberId && existingMember.ProjectId == projectId,
                cancellationToken);

        if (member is null)
        {
            throw new NotFoundAppException("Project member not found.");
        }

        _projectAuthorizationService.EnsureOwnerMemberIsNotRemoved(member);

        _dbContext.ProjectMembers.Remove(member);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static ProjectMemberDto MapToDto(ProjectMember member) =>
        new()
        {
            Id = member.Id,
            ProjectId = member.ProjectId,
            UserId = member.UserId,
            FullName = member.User.FullName,
            Email = member.User.Email,
            AvatarUrl = member.User.AvatarUrl,
            ProjectRole = member.ProjectRole,
            JoinedAt = member.JoinedAt
        };
}
