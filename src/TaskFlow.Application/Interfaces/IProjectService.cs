using TaskFlow.Application.DTOs.Projects;

namespace TaskFlow.Application.Interfaces;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(CancellationToken cancellationToken);

    Task<ProjectDto> GetProjectByIdAsync(Guid projectId, CancellationToken cancellationToken);

    Task<ProjectDto> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken);

    Task<ProjectDto> UpdateProjectAsync(
        Guid projectId,
        UpdateProjectRequest request,
        CancellationToken cancellationToken);

    Task ArchiveProjectAsync(Guid projectId, CancellationToken cancellationToken);
}
