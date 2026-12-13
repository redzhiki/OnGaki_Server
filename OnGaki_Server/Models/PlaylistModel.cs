using System;

namespace OnGaki_Server.Models;

public class PlaylistModel
{
    public Guid Id {get; set;}
    public string PlaylistType {get; set;} = string.Empty!;
    public bool IsUserOwner {get; set;} = false;
    public bool IsUserCollaborated {get; set;} = false;
    public string Title {get; set;} = null!;
    public string? Description {get; set;}
    public string Slug {get; set;} = null!;
    public string? CoverPath {get; set;}
    public List<UsersPlaylist>? Users {get; set;}
    public DateTime CreatedAt {get; set;}
    public DateTime UpdatedAt {get; set;}
}

public class PlaylistItemModel
{
    public Guid Id {get; set;}
    public string Title {get; set;} = null!;
    public string Slug {get; set;} = null!;
    public string? CoverPath {get; set;} = null!;
    public DateTime CreatedAt {get; set;}
    public DateTime UpdatedAt {get; set;}
}

public class TrackItemPlaylistModel
{
    public TrackItemModel Track {get; set;} = null!;
    public int Position {get; set;}
    public UserModel? UserAdded {get; set;}
    public DateTime AddedAt {get; set;}
}

public class UsersPlaylist
{
    public UserModel User {get; set;} = null!;
    public int Position {get; set;}
    public DateTime AddedAt {get; set;}
}
