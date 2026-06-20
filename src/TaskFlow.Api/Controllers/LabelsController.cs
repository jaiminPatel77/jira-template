using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.DTOs.Labels;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Api.Controllers;

[Authorize]
[ApiController]
public sealed class LabelsController : ControllerBase
{
    private readonly ILabelService _labelService;
    private readonly IValidator<CreateLabelRequest> _createValidator;
    private readonly IValidator<UpdateLabelRequest> _updateValidator;

    public LabelsController(
        ILabelService labelService,
        IValidator<CreateLabelRequest> createValidator,
        IValidator<UpdateLabelRequest> updateValidator)
    {
        _labelService = labelService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet("api/projects/{projectId:guid}/labels")]
    public async Task<ActionResult<IReadOnlyList<LabelDto>>> GetLabelsByProject(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var labels = await _labelService.GetLabelsByProjectAsync(projectId, cancellationToken);
        return Ok(labels);
    }

    [HttpPost("api/projects/{projectId:guid}/labels")]
    public async Task<ActionResult<LabelDto>> CreateLabel(
        Guid projectId,
        [FromBody] CreateLabelRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(CreateValidationError(validationResult));
        }

        var label = await _labelService.CreateLabelAsync(projectId, request, cancellationToken);
        return CreatedAtAction(nameof(GetLabelsByProject), new { projectId }, label);
    }

    [HttpPut("api/labels/{labelId:guid}")]
    public async Task<ActionResult<LabelDto>> UpdateLabel(
        Guid labelId,
        [FromBody] UpdateLabelRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(CreateValidationError(validationResult));
        }

        var label = await _labelService.UpdateLabelAsync(labelId, request, cancellationToken);
        return Ok(label);
    }

    [HttpDelete("api/labels/{labelId:guid}")]
    public async Task<IActionResult> DeleteLabel(Guid labelId, CancellationToken cancellationToken)
    {
        await _labelService.DeleteLabelAsync(labelId, cancellationToken);
        return NoContent();
    }

    [HttpPost("api/issues/{issueId:guid}/labels/{labelId:guid}")]
    public async Task<IActionResult> AssignLabelToIssue(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken)
    {
        await _labelService.AssignLabelToIssueAsync(issueId, labelId, cancellationToken);
        return NoContent();
    }

    [HttpDelete("api/issues/{issueId:guid}/labels/{labelId:guid}")]
    public async Task<IActionResult> RemoveLabelFromIssue(
        Guid issueId,
        Guid labelId,
        CancellationToken cancellationToken)
    {
        await _labelService.RemoveLabelFromIssueAsync(issueId, labelId, cancellationToken);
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
