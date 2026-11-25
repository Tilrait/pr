
using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public sealed class CustomGroupMemberRepository(AppDbContext db) : ICustomGroupMemberRepository
{
    public async Task<IReadOnlyList<CustomGroupMember>> GetAllAsync(
        int? customGroupId,
        int? studentId,
        string? studentName,
        CancellationToken cancellationToken)
    {
        IQueryable<CustomGroupMember> query = db.CustomGroupMembers
            .AsNoTracking()
            .Include(x => x.Student)
            .Include(x => x.CustomGroup);

        if (customGroupId.HasValue)
        {
            query = query.Where(x => x.CustomGroupId == customGroupId.Value);
        }

        if (studentId.HasValue)
        {
            query = query.Where(x => x.StudentId == studentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(studentName))
        {
            string pattern = $"%{studentName.Trim()}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Student.LastName + " " + x.Student.FirstName + " " + (x.Student.Patronymic ?? ""), pattern));
        }

        return await query
            .OrderBy(x => x.Student.LastName)
            .ThenBy(x => x.Student.FirstName)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomGroupMember?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await db.CustomGroupMembers
            .Include(x => x.Student)
            .Include(x => x.CustomGroup)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<CustomGroupMember?> GetByPairAsync(
        int customGroupId,
        int studentId,
        CancellationToken cancellationToken)
    {
        return await db.CustomGroupMembers
            .FirstOrDefaultAsync(
                x => x.CustomGroupId == customGroupId && x.StudentId == studentId,
                cancellationToken);
    }

    public async Task<CustomGroupMember> AddAsync(
        CustomGroupMember member,
        CancellationToken cancellationToken)
    {
        db.CustomGroupMembers.Add(member);

        await db.SaveChangesAsync(cancellationToken);

        return member;
    }

    public async Task DeleteAsync(
        CustomGroupMember member,
        CancellationToken cancellationToken)
    {
        db.CustomGroupMembers.Remove(member);

        await db.SaveChangesAsync(cancellationToken);
    }
}
