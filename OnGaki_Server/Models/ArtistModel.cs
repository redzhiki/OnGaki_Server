using System;

namespace OnGaki_Server.Models;

public class ArtistModel
{
    public Guid Id {get; set;}
    public string Name {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public string? Description {get; set;}
    public string VerificationStatus {get; set;} = null!;
    public string? AvatarPath {get; set;}
    public string? HeaderPath {get; set;}
    public long ListenersPerMonthCount {get; set;}
    public int FollowersCount {get; set;}
    public bool IsFollowed {get; set;}
}

public class ArtistItemModel
{
    public Guid Id {get; set;}
    public string Name {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public string? AvatarPath {get; set;}
    public bool IsFollowed {get; set;}
}

public class ArtistTrackItemModel
{
    public TrackItemModel Track {get; set;} = null!;
    public long ListingCount {get; set;}
}
