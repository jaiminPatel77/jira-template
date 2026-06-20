using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.DTOs.ProjectMembers;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects/{projectId:guid}/members")]
public sealed class ProjectMembersController : ControllerBase
{
    private readonly IProjectMemberService _projectMemberService;
    private readonly IValidator<AddProjectMemberRequest> _addValidator;
    private readonly IValidator<UpdateProjectMemberRoleRequest> _updateValidator;

    public ProjectMembersController(
        IProjectMemberService projectMemberService,
        IValidator<AddProjectMemberRequest> addValidator,
        IValidator<UpdateProjectMemberRoleRequest> updateValidator)
    {
        _projectMemberService = projectMemberService;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProjectMemberDto>>> GetMembers(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var members = await _projectMemberService.GetMembersAsync(projectId, cancellationToken);
        return Ok(members);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectMemberDto>> AddMember(
        Guid projectId,
        [FromBody] AddProjectMemberRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _addValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(CreateValidationError(validationResult));
        }

        var member = await _projectMemberService.AddMemberAsync(projectId, request, cancellationToken);
        return CreatedAtAction(nameof(GetMembers), new { projectId }, member);
    }

    [HttpPut("{memberId:guid}")]
    public async Task<ActionResult<ProjectMemberDto>> UpdateMemberRole(
        Guid projectId,
        Guid memberId,
        [FromBody] UpdateProjectMemberRoleRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(CreateValidationError(validationResult));
        }

        var member = await _projectMemberService.UpdateMemberRoleAsync(
            projectId,
            memberId,
            request,
            cancellationToken);

        return Ok(member);
    }

    [HttpDelete("{memberId:guid}")]
    public async Task<IActionResult> RemoveMember(
        Guid projectId,
        Guid memberId,
        CancellationToken cancellationToken)
    {
        await _projectMemberService.RemoveMemberAsync(projectId, memberId, cancellationToken);
        return NoContent();
    }

    private static ApiErrorResponse CreateValidationError(FluentValidation.Results.ValidationResult validationResult) =>
        new()
        {
            Message = "Validation failed.",
            Errors = validationResult.Errors
                .Select(error => error.ErrorMessage)
                .ToList()
        };
}
