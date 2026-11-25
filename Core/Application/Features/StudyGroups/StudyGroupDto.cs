using Domain.Entities;

namespace Application.Features.StudyGroups;

public sealed record StudyGroupDto(
    int Id,
    string Name,
    int SuborganizationId,
    int? StudyProgramId,
    int? StudyPlanId,
    string? SuborganizationName,
    string? StudyProgramName,
    string? StudyPlanName)
{
    public static StudyGroupDto From(StudyGroup studyGroup)
    {
        return new StudyGroupDto(
            studyGroup.Id,
            studyGroup.Name,
            studyGroup.SuborganizationId,
            studyGroup.StudyProgramId,
            studyGroup.StudyPlanId,
            studyGroup.Suborganization?.Name,
            studyGroup.StudyProgram is null
                ? null
                : $"{studyGroup.StudyProgram.SpecialtyCode} {studyGroup.StudyProgram.Name}",
            studyGroup.StudyPlan is null
                ? null
                : studyGroup.StudyPlan.Name
                    ?? $"Поступление {studyGroup.StudyPlan.AdmissionYear}, база {studyGroup.StudyPlan.AdmissionBase}");
    }
}
