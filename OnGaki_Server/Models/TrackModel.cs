using System;

namespace OnGaki_Server.Models;

public class TrackModel
{
    public Guid Id {get; set;}
    public string Title {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public string AudioPath {get; set;} = null!;
    public int DuraionMs {get; set;} = -1;
    public bool IsExlicit {get; set;}
    public bool IsLiked {get; set;}
    public List<TrackArtists> Artists {get; set;} = new();
    public AlbumItemModel Album {get; set;} = null!;
}

public class TrackItemModel
{
    public Guid Id {get; set;}
    public string Title {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public int DurationMs {get; set;} = -1;
    public bool IsExlicit {get; set;}
    public bool IsLiked {get; set;}
    public List<TrackArtists> Artists {get; set;} = new();
    public AlbumItemModel Album {get; set;} = null!;
}

public class TrackArtists
{
    public ArtistItemModel Artist {get; set;} = null!;
    public string ArtistRole {get; set;} = null!;
    public int Position {get; set;}
}
