
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICustomGroupMemberRepository
{
    Task<IReadOnlyList<CustomGroupMember>> GetAllAsync(
        int? customGroupId,
        int? studentId,
        string? studentName,
        CancellationToken cancellationToken);

    Task<CustomGroupMember?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<CustomGroupMember?> GetByPairAsync(
        int customGroupId,
        int studentId,
        CancellationToken cancellationToken);

    Task<CustomGroupMember> AddAsync(CustomGroupMember member, CancellationToken cancellationToken);

    Task DeleteAsync(CustomGroupMember member, CancellationToken cancellationToken);
}
