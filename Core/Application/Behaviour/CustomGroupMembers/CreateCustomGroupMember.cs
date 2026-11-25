
using Application.Features.CustomGroupMembers;
using Application.Interfaces.Repositories;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Behaviour.CustomGroupMembers;

public sealed record CreateCustomGroupMemberCommand(
    int CustomGroupId,
    int StudentId)
    : IRequest<CustomGroupMemberDto>;

public sealed class CreateCustomGroupMemberCommandValidator
    : AbstractValidator<CreateCustomGroupMemberCommand>
{
    public CreateCustomGroupMemberCommandValidator()
    {
        RuleFor(x => x.CustomGroupId)
            .GreaterThan(0).WithMessage("Выберите группу.");

        RuleFor(x => x.StudentId)
            .GreaterThan(0).WithMessage("Выберите студента.");
    }
}

public sealed class CreateCustomGroupMemberCommandHandler(
    ICustomGroupMemberRepository memberRepository,
    ICustomGroupRepository customGroupRepository,
    IStudentRepository studentRepository,
    IValidator<CreateCustomGroupMemberCommand> validator)
    : IRequestHandler<CreateCustomGroupMemberCommand, CustomGroupMemberDto>
{
    public async Task<CustomGroupMemberDto> Handle(
        CreateCustomGroupMemberCommand request,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        if (await customGroupRepository.GetByIdAsync(request.CustomGroupId, cancellationToken) is null)
        {
            throw new Application.Features.CustomGroups.CustomGroupNotFoundException(request.CustomGroupId);
        }

        if (await GetStudent(request.StudentId, cancellationToken) is null)
        {
            throw new Application.Features.Students.StudentNotFoundException(request.StudentId);
        }

        CustomGroupMember? existing = await memberRepository.GetByPairAsync(
            request.CustomGroupId,
            request.StudentId,
            cancellationToken);

        if (existing is not null)
        {
            throw new CustomGroupMemberAlreadyExistsException(request.CustomGroupId, request.StudentId);
        }

        CustomGroupMember member = new CustomGroupMember
        {
            CustomGroupId = request.CustomGroupId,
            StudentId = request.StudentId,
        };

        CustomGroupMember created = await memberRepository.AddAsync(member, cancellationToken);

        CustomGroupMember? withRelations = await memberRepository.GetByIdAsync(created.Id, cancellationToken);

        return CustomGroupMemberDto.From(withRelations ?? created);
    }

    private async Task<Domain.Entities.Student?> GetStudent(int studentId, CancellationToken cancellationToken)
    {
        return await studentRepository.GetByIdAsync(studentId, cancellationToken);
    }
}
