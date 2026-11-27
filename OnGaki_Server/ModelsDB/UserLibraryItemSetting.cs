using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class UserLibraryItemSetting
{
    public Guid UserId { get; set; }

    public string ItemType { get; set; } = null!;

    public Guid ItemId { get; set; }

    public bool IsPinned { get; set; }

    public int? Position { get; set; }

    public DateTime? LastOpenedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
