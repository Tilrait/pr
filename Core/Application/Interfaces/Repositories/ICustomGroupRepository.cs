
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICustomGroupRepository
{
    Task<IReadOnlyList<CustomGroup>> GetAllAsync(
        string? search,
        int? studyProgramId,
        CancellationToken cancellationToken);

    Task<CustomGroup?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> NameExistsAsync(
        string name,
        int? excludingId,
        CancellationToken cancellationToken);

    Task<CustomGroup> AddAsync(CustomGroup customGroup, CancellationToken cancellationToken);

    Task UpdateAsync(CustomGroup customGroup, CancellationToken cancellationToken);

    Task DeleteAsync(CustomGroup customGroup, CancellationToken cancellationToken);
}
