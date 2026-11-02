using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class UserTrackListen
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid TrackId { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public long ListenedMs { get; set; }

    public bool Completed { get; set; }

    public int? TrackDurationMs { get; set; }

    public int UniqueListenedMs { get; set; }

    public bool RoyaltyEligible { get; set; }

    public DateTime? RoyaltyCheckedAt { get; set; }

    public string? RoyaltyRejectionReason { get; set; }

    public virtual Track Track { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
