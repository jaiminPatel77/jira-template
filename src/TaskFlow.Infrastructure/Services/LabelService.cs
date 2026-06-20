using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.DTOs.Labels;
using TaskFlow.Application.Exceptions;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Services;

public sealed class LabelService : ILabelService
{
    private readonly AppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IProjectAuthorizationService _projectAuthorizationService;

    public LabelService(
        AppDbContext dbContext,
        ICurrentUserService currentUserService,
        IProjectAuthorizationService projectAuthorizationService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _projectAuthorizationService = projectAuthorizationService;
    }

    public async Task<IReadOnlyList<LabelDto>> GetLabelsByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanViewProjectAsync(projectId, cancellationToken);

        var labels = await _dbContext.Labels
            .AsNoTracking()
            .Where(label => label.ProjectId == projectId)
            .OrderBy(label => label.Name)
            .ToListAsync(cancellationToken);

        return labels.Select(MapToDto).ToList();
    }

    public async Task<LabelDto> CreateLabelAsync(
        Guid projectId,
        CreateLabelRequest request,
        CancellationToken cancellationToken)
    {
        await _projectAuthorizationService.EnsureCanManageLabelDefinitionsAsync(projectId, cancellationToken);

        var normalizedName = request.Name.Trim();

        var nameExists = await _dbContext.Labels
            .AnyAsync(
                label => label.ProjectId == projectId && label.Name == normalizedName,
                cancellationToken);

        if (nameExists)
        {
            throw new ConflictAppException("A label with this name already exists in the project.");
        }

        var label = new Label
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Name = normalizedName,
            Color = request.Color.Trim()
        };

        _dbContext.Labels.Add(label);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(label);
    }

    public async Task<LabelDto> UpdateLabelAsync(
        Guid labelId,
        UpdateLabelRequest request,
        CancellationToken cancellationToken)
    {
        var label = await GetLabelOrThrowAsync(labelId, cancellationToken);
        await _projectAuthorizationService.EnsureCanManageLabelDefinitionsAsync(label.ProjectId, cancellationToken);

        var normalizedName = request.Name.Trim();

        var nameExists = await _dbContext.Labels
            .AnyAsync(
                existingLabel => existingLabel.ProjectId == label.ProjectId
                    && existingLabel.Name == normalizedName
                    && existingLabel.Id != labelId,
                cancellationToken);

        if (nameExists)
        {
            throw new ConflictAppException("A label with this name already exists in the project.");
        }

        label.Name = normalizedName;
        label.Color = request.Color.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(label);
    }

    public async Task DeleteLabelAsync(Guid labelId, CancellationToken cancellationToken)
    {
        var label = await GetLabelOrThrowAsync(labelId, cancellationToken);
        await _projectAuthorizationService.EnsureCanManageLabelDefinitionsAsync(label.ProjectId, cancellationToken);

        _dbContext.Labels.Remove(label);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AssignLabelToIssueAsync(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken)
    {
        var issue = await GetIssueOrThrowAsync(issueId, cancellationToken);
        await _projectAuthorizationService.EnsureCanAssignRemoveLabelsAsync(issue.ProjectId, cancellationToken);

        var label = await _dbContext.Labels
            .AsNoTracking()
            .FirstOrDefaultAsync(existingLabel => existingLabel.Id == labelId, cancellationToken);

        if (label is null)
        {
            throw new NotFoundAppException("Label not found.");
        }

        if (label.ProjectId != issue.ProjectId)
        {
            throw new BadRequestAppException("Label does not belong to the same project as the issue.");
        }

        var alreadyAssigned = await _dbContext.IssueLabels
            .AnyAsync(
                issueLabel => issueLabel.IssueId == issueId && issueLabel.LabelId == labelId,
                cancellationToken);

        if (alreadyAssigned)
        {
            throw new ConflictAppException("This label is already assigned to the issue.");
        }

        _dbContext.IssueLabels.Add(new IssueLabel
        {
            IssueId = issueId,
            LabelId = labelId
        });

        AddIssueActivity(
            issueId,
            IssueActivityAction.LabelAdded,
            oldValue: null,
            newValue: label.Name);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveLabelFromIssueAsync(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken)
    {
        var issue = await GetIssueOrThrowAsync(issueId, cancellationToken);
        await _projectAuthorizationService.EnsureCanAssignRemoveLabelsAsync(issue.ProjectId, cancellationToken);

        var issueLabel = await _dbContext.IssueLabels
            .Include(link => link.Label)
            .FirstOrDefaultAsync(
                link => link.IssueId == issueId && link.LabelId == labelId,
                cancellationToken);

        if (issueLabel is null)
        {
            throw new NotFoundAppException("Label is not assigned to this issue.");
        }

        var labelName = issueLabel.Label.Name;

        _dbContext.IssueLabels.Remove(issueLabel);

        AddIssueActivity(
            issueId,
            IssueActivityAction.LabelRemoved,
            oldValue: labelName,
            newValue: null);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Label> GetLabelOrThrowAsync(Guid labelId, CancellationToken cancellationToken)
    {
        var label = await _dbContext.Labels
            .FirstOrDefaultAsync(existingLabel => existingLabel.Id == labelId, cancellationToken);

        if (label is null)
        {
            throw new NotFoundAppException("Label not found.");
        }

        return label;
    }

    private async Task<Issue> GetIssueOrThrowAsync(Guid issueId, CancellationToken cancellationToken)
    {
        var issue = await _dbContext.Issues
            .AsNoTracking()
            .FirstOrDefaultAsync(existingIssue => existingIssue.Id == issueId, cancellationToken);

        if (issue is null)
        {
            throw new NotFoundAppException("Issue not found.");
        }

        return issue;
    }

    private void AddIssueActivity(
        Guid issueId,
        IssueActivityAction action,
        string? oldValue,
        string? newValue)
    {
        _dbContext.IssueActivities.Add(new IssueActivity
        {
            Id = Guid.NewGuid(),
            IssueId = issueId,
            UserId = _currentUserService.GetCurrentUserId(),
            Action = action,
            OldValue = oldValue,
            NewValue = newValue,
            CreatedAt = DateTime.UtcNow
        });
    }

    private static LabelDto MapToDto(Label label) =>
        new()
        {
            Id = label.Id,
            ProjectId = label.ProjectId,
            Name = label.Name,
            Color = label.Color
        };
}
