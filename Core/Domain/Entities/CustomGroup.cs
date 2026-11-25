using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class CustomGroup
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int? StudyProgramId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual StudyProgram? StudyProgram { get; set; }

    public virtual ICollection<CustomGroupMember> Members { get; set; } = new List<CustomGroupMember>();
}
