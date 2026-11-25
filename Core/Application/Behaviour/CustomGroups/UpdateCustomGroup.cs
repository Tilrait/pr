
using Application.Features.CustomGroups;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Behaviour.CustomGroups;

public sealed record UpdateCustomGroupCommand(
    int Id,
    string Name,
    string? Description,
    int? StudyProgramId)
    : IRequest<CustomGroupDto>;

public sealed class UpdateCustomGroupCommandValidator
    : AbstractValidator<UpdateCustomGroupCommand>
{
    public UpdateCustomGroupCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название группы обязательно.")
            .MaximumLength(255).WithMessage("Название не должно превышать 255 символов.");

        RuleFor(x => x.StudyProgramId)
            .Must(x => !x.HasValue || x.Value > 0)
            .WithMessage("Некорректная образовательная программа.");
    }
}

public sealed class UpdateCustomGroupCommandHandler(
    ICustomGroupRepository repository,
    IValidator<UpdateCustomGroupCommand> validator)
    : IRequestHandler<UpdateCustomGroupCommand, CustomGroupDto>
{
    public async Task<CustomGroupDto> Handle(
        UpdateCustomGroupCommand request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        CustomGroup? customGroup = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (customGroup is null)
        {
            throw new CustomGroupNotFoundException(request.Id);
        }

        string name = request.Name.Trim();

        bool nameExists = await repository.NameExistsAsync(name, request.Id, cancellationToken);

        if (nameExists)
        {
            throw new CustomGroupNameConflictException(name);
        }

        customGroup.Name = name;
        customGroup.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        customGroup.StudyProgramId = request.StudyProgramId;

        await repository.UpdateAsync(customGroup, cancellationToken);

        return CustomGroupDto.From(customGroup);
    }
}
