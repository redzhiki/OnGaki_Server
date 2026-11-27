using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class PlaylistCollaborator
{
    public Guid PlaylistId { get; set; }

    public Guid UserId { get; set; }

    public DateTime AddedAt { get; set; }

    public Guid? AddedByUserId { get; set; }

    public virtual User? AddedByUser { get; set; }

    public virtual Playlist Playlist { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
