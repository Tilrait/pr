
using Application.Features.CustomGroupMembers;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Behaviour.CustomGroupMembers;

public sealed record GetCustomGroupMemberByIdQuery(int Id) : IRequest<CustomGroupMemberDto>;

public sealed class GetCustomGroupMemberByIdQueryHandler(
    ICustomGroupMemberRepository repository)
    : IRequestHandler<GetCustomGroupMemberByIdQuery, CustomGroupMemberDto>
{
    public async Task<CustomGroupMemberDto> Handle(
        GetCustomGroupMemberByIdQuery request,
        CancellationToken cancellationToken)
    {
        Domain.Entities.CustomGroupMember? member = await repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (member is null)
        {
            throw new CustomGroupMemberNotFoundException(request.Id);
        }

        return CustomGroupMemberDto.From(member);
    }
}
