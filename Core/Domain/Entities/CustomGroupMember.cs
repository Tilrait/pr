using System;
using System.Collections.Generic;

namespace Domain.Entities;

public partial class CustomGroupMember
{
    public int Id { get; set; }

    public int CustomGroupId { get; set; }

    public int StudentId { get; set; }

    public virtual CustomGroup CustomGroup { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
