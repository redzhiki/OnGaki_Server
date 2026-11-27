using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class PlaylistTrack
{
    public Guid Id { get; set; }

    public Guid PlaylistId { get; set; }

    public Guid TrackId { get; set; }

    public int Position { get; set; }

    public Guid? AddedByUserId { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual User? AddedByUser { get; set; }

    public virtual Playlist Playlist { get; set; } = null!;

    public virtual Track Track { get; set; } = null!;
}
