using FluentValidation;
using TaskFlow.Application.DTOs.Projects;

namespace TaskFlow.Application.Validators.Projects;

public sealed class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.Key)
            .NotEmpty()
            .MaximumLength(10)
            .Must(key => key.Trim().ToUpperInvariant().All(character =>
                character is >= 'A' and <= 'Z' || character is >= '0' and <= '9'))
            .WithMessage("Project key must contain uppercase letters and numbers only.");

        RuleFor(request => request.Description)
            .MaximumLength(1000);
    }
}

public sealed class UpdateProjectRequestValidator : AbstractValidator<UpdateProjectRequest>
{
    public UpdateProjectRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(request => request.Description)
            .MaximumLength(1000);
    }
}
