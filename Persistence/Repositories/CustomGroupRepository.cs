
using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public sealed class CustomGroupRepository(AppDbContext db) : ICustomGroupRepository
{
    public async Task<IReadOnlyList<CustomGroup>> GetAllAsync(
        string? search,
        int? studyProgramId,
        CancellationToken cancellationToken)
    {
        IQueryable<CustomGroup> query = db.CustomGroups
            .AsNoTracking()
            .Include(x => x.StudyProgram);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                EF.Functions.ILike(x.Name, $"%{search.Trim()}%"));
        }

        if (studyProgramId.HasValue)
        {
            query = query.Where(x => x.StudyProgramId == studyProgramId.Value);
        }

        return await query
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomGroup?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await db.CustomGroups
            .Include(x => x.StudyProgram)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> NameExistsAsync(
        string name,
        int? excludingId,
        CancellationToken cancellationToken)
    {
        return await db.CustomGroups.AnyAsync(
            x => x.Name == name &&
                 (!excludingId.HasValue || x.Id != excludingId.Value),
            cancellationToken);
    }

    public async Task<CustomGroup> AddAsync(
        CustomGroup customGroup,
        CancellationToken cancellationToken)
    {
        db.CustomGroups.Add(customGroup);

        await db.SaveChangesAsync(cancellationToken);

        return customGroup;
    }

    public async Task UpdateAsync(
        CustomGroup customGroup,
        CancellationToken cancellationToken)
    {
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        CustomGroup customGroup,
        CancellationToken cancellationToken)
    {
        db.CustomGroups.Remove(customGroup);

        await db.SaveChangesAsync(cancellationToken);
    }
}
