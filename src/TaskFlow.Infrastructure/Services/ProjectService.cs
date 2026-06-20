using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.DTOs.Projects;
using TaskFlow.Application.Exceptions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Services;

public sealed class ProjectService : IProjectService
{
    private readonly AppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IProjectAuthorizationService _projectAuthorizationService;

    public ProjectService(
        AppDbContext dbContext,
        ICurrentUserService currentUserService,
        IProjectAuthorizationService projectAuthorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _projectAuthorizationService = projectAuthorizationService;
    }

    public async Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken)
    {
        var query = _dbContext.Projects
            .AsNoTracking()
            .Include(project => project.OwnerUser)
            .Where(project => !project.IsArchived);

        if (_currentUserService.GetCurrentUserRole() != UserRole.Admin)
        {
            var userId = _currentUserService.GetCurrentUserId();
            query = query.Where(project =>
                project.Members.Any(member => member.UserId == userId));
        }

        var projects = await query
            .OrderByDescending(project => project.UpdatedAt)
            .ToListAsync(cancellationToken);

        return await MapProjectsAsync(projects, cancellationToken);
    }

    public async Task<ProjectDto> GetProjectByIdAsync(Guid projectId, CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanViewProjectAsync(projectId, cancellationToken);

        var project = await _dbContext.Projects
            .AsNoTracking()
            .Include(existingProject => existingProject.OwnerUser)
            .FirstOrDefaultAsync(existingProject => existingProject.Id == projectId, cancellationToken);

        if (project is null)
        {
            throw new NotFoundAppException("Project not found.");
        }

        var mappedProjects = await MapProjectsAsync([project], cancellationToken);
        return mappedProjects[0];
    }

    public async Task<ProjectDto> CreateProjectAsync(
        CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedKey = request.Key.Trim().ToUpperInvariant();
        var keyExists = await _dbContext.Projects
            .AnyAsync(project => project.Key == normalizedKey, cancellationToken);

        if (keyExists)
        {
            throw new ConflictAppException("A project with this key already exists.");
        }

        var userId = _currentUserService.GetCurrentUserId();
        var utcNow = DateTime.UtcNow;

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Key = normalizedKey,
            Description = request.Description.Trim(),
            OwnerUserId = userId,
            CreatedAt = utcNow,
            UpdatedAt = utcNow,
            IsArchived = false
        };

        var ownerMember = new ProjectMember
        {
            Id = Guid.NewGuid(),
            ProjectId = project.Id,
            UserId = userId,
            ProjectRole = ProjectRole.Owner,
            JoinedAt = utcNow
        };

        _dbContext.Projects.Add(project);
        _dbContext.ProjectMembers.Add(ownerMember);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await _dbContext.Entry(project).Reference(existingProject => existingProject.OwnerUser).LoadAsync(cancellationToken);

        var mappedProjects = await MapProjectsAsync([project], cancellationToken);
        return mappedProjects[0];
    }

    public async Task<ProjectDto> UpdateProjectAsync(
        Guid projectId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanEditProjectAsync(projectId, cancellationToken);

        var project = await _dbContext.Projects
            .Include(existingProject => existingProject.OwnerUser)
            .FirstOrDefaultAsync(existingProject => existingProject.Id == projectId, cancellationToken);

        if (project is null)
        {
            throw new NotFoundAppException("Project not found.");
        }

        project.Name = request.Name.Trim();
        project.Description = request.Description.Trim();
        project.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        var mappedProjects = await MapProjectsAsync([project], cancellationToken);
        return mappedProjects[0];
    }

    public async Task ArchiveProjectAsync(Guid projectId, CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanEditProjectAsync(projectId, cancellationToken);

        var project = await _dbContext.Projects
            .FirstOrDefaultAsync(existingProject => existingProject.Id == projectId, cancellationToken);

        if (project is null)
        {
            throw new NotFoundAppException("Project not found.");
        }

        project.IsArchived = true;
        project.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ProjectDto>> MapProjectsAsync(
        IReadOnlyList<Project> projects,
        CancellationToken cancellationToken)
    {
        if (projects.Count == 0)
        {
            return [];
        }

        var projectIds = projects.Select(project => project.Id).ToList();

        var memberCounts = await _dbContext.ProjectMembers
            .AsNoTracking()
            .Where(member => projectIds.Contains(member.ProjectId))
            .GroupBy(member => member.ProjectId)
            .Select(group => new { ProjectId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.ProjectId, item => item.Count, cancellationToken);

        var issueCounts = await _dbContext.Issues
            .AsNoTracking()
            .Where(issue => projectIds.Contains(issue.ProjectId))
            .GroupBy(issue => issue.ProjectId)
            .Select(group => new { ProjectId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.ProjectId, item => item.Count, cancellationToken);

        return projects
            .Select(project => new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Key = project.Key,
                Description = project.Description,
                OwnerUserId = project.OwnerUserId,
                OwnerName = project.OwnerUser.FullName,
                CreatedAt = project.CreatedAt,
                UpdatedAt = project.UpdatedAt,
                IsArchived = project.IsArchived,
                MemberCount = memberCounts.GetValueOrDefault(project.Id),
                IssueCount = issueCounts.GetValueOrDefault(project.Id)
            })
            .ToList();
    }
}
