
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.CustomGroupMembers;

public sealed record DeleteCustomGroupMemberCommand(int Id) : IRequest<bool>;

public sealed class DeleteCustomGroupMemberCommandHandler(
    ICustomGroupMemberRepository repository)
    : IRequestHandler<DeleteCustomGroupMemberCommand, bool>
{
    public async Task<bool> Handle(
        DeleteCustomGroupMemberCommand request,
        CancellationToken cancellationToken)
    {
        CustomGroupMember? member = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (member is null)
        {
            return false;
        }

        await repository.DeleteAsync(member, cancellationToken);

        return true;
    }
}
