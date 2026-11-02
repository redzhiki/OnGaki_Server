using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class UserTrackLike
{
    public Guid UserId { get; set; }

    public Guid TrackId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Track Track { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
