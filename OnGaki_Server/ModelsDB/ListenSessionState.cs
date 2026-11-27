using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class ListenSessionState
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid TrackId { get; set; }

    public int? DurationMs { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime LastEventAt { get; set; }

    public long LastSequence { get; set; }

    public bool Playing { get; set; }

    public bool Closed { get; set; }

    public int PositionMs { get; set; }

    public long ListenedMs { get; set; }

    public string RangesJson { get; set; } = null!;
}
