
using Application.Features.CustomGroups;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Behaviour.CustomGroups;

public sealed record PatchCustomGroupCommand(
    int Id,
    string? Name,
    string? Description,
    int? StudyProgramId,
    bool HasName,
    bool HasDescription,
    bool HasStudyProgramId)
    : IRequest<CustomGroupDto>;

public sealed class PatchCustomGroupCommandValidator
    : AbstractValidator<PatchCustomGroupCommand>
{
    public PatchCustomGroupCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x)
            .Must(x => x.HasName || x.HasDescription || x.HasStudyProgramId)
            .WithMessage("At least one field must be provided.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(255)
            .When(x => x.HasName);

        RuleFor(x => x.StudyProgramId)
            .Must(x => !x.HasValue || x.Value > 0)
            .When(x => x.HasStudyProgramId);
    }
}

public sealed class PatchCustomGroupCommandHandler(
    ICustomGroupRepository repository,
    IValidator<PatchCustomGroupCommand> validator)
    : IRequestHandler<PatchCustomGroupCommand, CustomGroupDto>
{
    public async Task<CustomGroupDto> Handle(
        PatchCustomGroupCommand request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        CustomGroup? customGroup = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (customGroup is null)
        {
            throw new CustomGroupNotFoundException(request.Id);
        }

        if (request.HasName)
        {
            string name = request.Name!.Trim();

            bool nameExists = await repository.NameExistsAsync(name, request.Id, cancellationToken);

            if (nameExists)
            {
                throw new CustomGroupNameConflictException(name);
            }

            customGroup.Name = name;
        }

        if (request.HasDescription)
        {
            customGroup.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        }

        if (request.HasStudyProgramId)
        {
            customGroup.StudyProgramId = request.StudyProgramId;
        }

        await repository.UpdateAsync(customGroup, cancellationToken);

        return CustomGroupDto.From(customGroup);
    }
}
