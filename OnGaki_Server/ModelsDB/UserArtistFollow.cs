using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class UserArtistFollow
{
    public Guid UserId { get; set; }

    public Guid ArtistId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Artist Artist { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
