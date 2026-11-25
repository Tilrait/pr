
using Application.Features.CustomGroups;
using Application.Interfaces.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Behaviour.CustomGroups;

public sealed record DeleteCustomGroupCommand(int Id) : IRequest<bool>;

public sealed class DeleteCustomGroupCommandHandler(
    ICustomGroupRepository repository)
    : IRequestHandler<DeleteCustomGroupCommand, bool>
{
    public async Task<bool> Handle(
        DeleteCustomGroupCommand request,
        CancellationToken cancellationToken)
    {
        CustomGroup? customGroup = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (customGroup is null)
        {
            return false;
        }

        await repository.DeleteAsync(customGroup, cancellationToken);

        return true;
    }
}
