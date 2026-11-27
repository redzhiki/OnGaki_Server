using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class Playlist
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Slug { get; set; } = null!;

    public string? CoverPath { get; set; }

    public Guid? OwnerUserId { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public Guid? TargetUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public long Version { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual User? OwnerUser { get; set; }

    public virtual ICollection<PlaylistCollaborator> PlaylistCollaborators { get; set; } = new List<PlaylistCollaborator>();

    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; } = new List<PlaylistTrack>();

    public virtual User? TargetUser { get; set; }
}
