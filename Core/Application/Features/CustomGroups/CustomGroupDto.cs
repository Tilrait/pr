using Domain.Entities;

namespace Application.Features.CustomGroups;

public sealed record CustomGroupDto(
    int Id,
    string Name,
    string? Description,
    int? StudyProgramId,
    string? StudyProgramName,
    DateTime CreatedAt)
{
    public static CustomGroupDto From(CustomGroup customGroup)
    {
        return new CustomGroupDto(
            customGroup.Id,
            customGroup.Name,
            customGroup.Description,
            customGroup.StudyProgramId,
            customGroup.StudyProgram is null
                ? null
                : $"{customGroup.StudyProgram.SpecialtyCode} {customGroup.StudyProgram.Name}",
            customGroup.CreatedAt);
    }
}
