
using Application.Features.CustomGroups;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Behaviour.CustomGroups;

public sealed record GetCustomGroupByIdQuery(int Id) : IRequest<CustomGroupDto>;

public sealed class GetCustomGroupByIdQueryHandler(
    ICustomGroupRepository repository)
    : IRequestHandler<GetCustomGroupByIdQuery, CustomGroupDto>
{
    public async Task<CustomGroupDto> Handle(
        GetCustomGroupByIdQuery request,
        CancellationToken cancellationToken)
    {
        Domain.Entities.CustomGroup? customGroup = await repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (customGroup is null)
        {
            throw new CustomGroupNotFoundException(request.Id);
        }

        return CustomGroupDto.From(customGroup);
    }
}
