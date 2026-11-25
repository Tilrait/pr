using Domain.Entities;

namespace Application.Features.CustomGroupMembers;

public sealed record CustomGroupMemberDto(
    int Id,
    int CustomGroupId,
    string CustomGroupName,
    int StudentId,
    string StudentFullName)
{
    public static CustomGroupMemberDto From(CustomGroupMember member)
    {
        return new CustomGroupMemberDto(
            member.Id,
            member.CustomGroupId,
            member.CustomGroup.Name,
            member.StudentId,
            $"{member.Student.LastName} {member.Student.FirstName} {member.Student.Patronymic}".Trim());
    }
}
