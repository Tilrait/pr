using System.Text.Json.Serialization;

namespace WebApi.Dtos.CustomGroups;

public sealed record CreateCustomGroupDto(string Name, string? Description, int? StudyProgramId);

public sealed record UpdateCustomGroupDto(string Name, string? Description, int? StudyProgramId);

public sealed class PatchCustomGroupDto
{
    private string? _name;
    private string? _description;
    private int? _studyProgramId;

    [JsonIgnore]
    public bool HasName { get; private set; }

    [JsonIgnore]
    public bool HasDescription { get; private set; }

    [JsonIgnore]
    public bool HasStudyProgramId { get; private set; }

    public string? Name
    {
        get => _name;
        set
        {
            _name = value;
            HasName = true;
        }
    }

    public string? Description
    {
        get => _description;
        set
        {
            _description = value;
            HasDescription = true;
        }
    }

    public int? StudyProgramId
    {
        get => _studyProgramId;
        set
        {
            _studyProgramId = value;
            HasStudyProgramId = true;
        }
    }
}
