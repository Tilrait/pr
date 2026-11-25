
using Application.Features.CustomGroups;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Behaviour.CustomGroups;

public sealed record CreateCustomGroupCommand(
    string Name,
    string? Description,
    int? StudyProgramId)
    : IRequest<CustomGroupDto>;

public sealed class CreateCustomGroupCommandValidator
    : AbstractValidator<CreateCustomGroupCommand>
{
    public CreateCustomGroupCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название группы обязательно.")
            .MaximumLength(255).WithMessage("Название не должно превышать 255 символов.");

        RuleFor(x => x.StudyProgramId)
            .Must(x => !x.HasValue || x.Value > 0)
            .WithMessage("Некорректная образовательная программа.");
    }
}

public sealed class CreateCustomGroupCommandHandler(
    ICustomGroupRepository repository,
    IValidator<CreateCustomGroupCommand> validator)
    : IRequestHandler<CreateCustomGroupCommand, CustomGroupDto>
{
    public async Task<CustomGroupDto> Handle(
        CreateCustomGroupCommand request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        string name = request.Name.Trim();

        bool nameExists = await repository.NameExistsAsync(name, null, cancellationToken);

        if (nameExists)
        {
            throw new CustomGroupNameConflictException(name);
        }

        CustomGroup customGroup = new CustomGroup
        {
            Name = name,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            StudyProgramId = request.StudyProgramId,
        };

        CustomGroup created = await repository.AddAsync(customGroup, cancellationToken);

        CustomGroup? withProgram = await repository.GetByIdAsync(created.Id, cancellationToken);

        return CustomGroupDto.From(withProgram ?? created);
    }
}
