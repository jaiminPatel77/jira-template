using TaskFlow.Application.DTOs.Labels;

namespace TaskFlow.Application.Interfaces;

public interface ILabelService
{
    Task<IReadOnlyList<LabelDto>> GetLabelsByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task<LabelDto> CreateLabelAsync(
        Guid projectId,
        CreateLabelRequest request,
        CancellationToken cancellationToken);

    Task<LabelDto> UpdateLabelAsync(
        Guid labelId,
        UpdateLabelRequest request,
        CancellationToken cancellationToken);

    Task DeleteLabelAsync(Guid labelId, CancellationToken cancellationToken);

    Task AssignLabelToIssueAsync(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken);

    Task RemoveLabelFromIssueAsync(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken);
}
