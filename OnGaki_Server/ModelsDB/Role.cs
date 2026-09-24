using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class Role
{
    public short Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
