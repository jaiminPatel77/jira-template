using FluentValidation;
using TaskFlow.Application.DTOs.ProjectMembers;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Validators.ProjectMembers;

public sealed class AddProjectMemberRequestValidator : AbstractValidator<AddProjectMemberRequest>
{
    public AddProjectMemberRequestValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(request => request.ProjectRole)
            .IsInEnum()
            .NotEqual(ProjectRole.Owner)
            .WithMessage("Project ownership cannot be assigned or transferred.");
    }
}

public sealed class UpdateProjectMemberRoleRequestValidator : AbstractValidator<UpdateProjectMemberRoleRequest>
{
    public UpdateProjectMemberRoleRequestValidator()
    {
        RuleFor(request => request.ProjectRole)
            .IsInEnum()
            .NotEqual(ProjectRole.Owner)
            .WithMessage("Project ownership cannot be assigned or transferred.");
    }
}
