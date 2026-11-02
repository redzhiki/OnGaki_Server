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
