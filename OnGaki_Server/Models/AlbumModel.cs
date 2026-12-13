using System;

namespace OnGaki_Server.Models;

public class AlbumModel
{
    public Guid Id {get; set;}
    public string Title {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public string AlbumType {get; set;} = null!;
    public DateTime Published {get; set;}
    public DateTime? VisibleFrom {get; set;}
    public string CoverPath {get; set;} = null!;
    public bool IsLiked {get; set;}
    public bool IsUpcoming {get; set;}
    public string? Desription {get; set;}
    public List<AlbumArtistModel> Artists {get; set;} = new();
    public List<AlbumTrackSlotModel> Tracks {get; set;} = new();
}

public class AlbumTrackSlotModel
{
    public TrackItemModel Track {get; set;} = null!;
    public bool IsAvailable {get; set;}
    public int DiscNumber { get; set; }
    public int TrackNumber { get; set; }
    public long ListingCount {get; set;}
}

public class AlbumItemModel
{
    public Guid Id {get; set;}
    public string Title {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public string AlbumType {get; set;} = null!;
    public string CoverPath {get; set;} = null!;
    public List<AlbumArtistModel> Artists = new();
}

public class AlbumArtistModel
{
    public ArtistItemModel Artist {get; set;} = new();
    public string ArtistRole {get; set;} = null!;
    public int Position {get; set;}
}

