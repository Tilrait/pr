
using Application.Features.CustomGroupMembers;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Behaviour.CustomGroupMembers;

public sealed record GetCustomGroupMembersQuery(
    int? CustomGroupId,
    int? StudentId,
    string? StudentName)
    : IRequest<IReadOnlyList<CustomGroupMemberDto>>;

public sealed class GetCustomGroupMembersQueryHandler(
    ICustomGroupMemberRepository repository)
    : IRequestHandler<GetCustomGroupMembersQuery, IReadOnlyList<CustomGroupMemberDto>>
{
    public async Task<IReadOnlyList<CustomGroupMemberDto>> Handle(
        GetCustomGroupMembersQuery request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Domain.Entities.CustomGroupMember> members =
            await repository.GetAllAsync(
                request.CustomGroupId,
                request.StudentId,
                request.StudentName,
                cancellationToken);

        return members.Select(CustomGroupMemberDto.From).ToArray();
    }
}
