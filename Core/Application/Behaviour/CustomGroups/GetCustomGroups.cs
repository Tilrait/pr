
using Application.Features.CustomGroups;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Behaviour.CustomGroups;

public sealed record GetCustomGroupsQuery(
    string? Search,
    int? StudyProgramId)
    : IRequest<IReadOnlyList<CustomGroupDto>>;

public sealed class GetCustomGroupsQueryHandler(
    ICustomGroupRepository repository)
    : IRequestHandler<GetCustomGroupsQuery, IReadOnlyList<CustomGroupDto>>
{
    public async Task<IReadOnlyList<CustomGroupDto>> Handle(
        GetCustomGroupsQuery request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Domain.Entities.CustomGroup> customGroups =
            await repository.GetAllAsync(
                request.Search,
                request.StudyProgramId,
                cancellationToken);

        return customGroups.Select(CustomGroupDto.From).ToArray();
    }
}
