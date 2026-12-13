using System;
using System.Collections.Generic;

namespace OnGaki_Server.ModelsDB;

public partial class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Username { get; set; } = null!;

    public short RoleId { get; set; }

    public string? CountryCode { get; set; }

    public string? AvatarPath { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateOnly Datebirth { get; set; }

    public virtual ICollection<AlbumCountryExclusion> AlbumCountryExclusions { get; set; } = new List<AlbumCountryExclusion>();

    public virtual ICollection<Album> Albums { get; set; } = new List<Album>();

    public virtual ICollection<ArtistMember> ArtistMembers { get; set; } = new List<ArtistMember>();

    public virtual ICollection<Contributor> Contributors { get; set; } = new List<Contributor>();

    public virtual Country? CountryCodeNavigation { get; set; }

    public virtual ICollection<PlaylistCollaborator> PlaylistCollaboratorAddedByUsers { get; set; } = new List<PlaylistCollaborator>();

    public virtual ICollection<PlaylistCollaborator> PlaylistCollaboratorUsers { get; set; } = new List<PlaylistCollaborator>();

    public virtual ICollection<Playlist> PlaylistCreatedByUsers { get; set; } = new List<Playlist>();

    public virtual ICollection<Playlist> PlaylistOwnerUsers { get; set; } = new List<Playlist>();

    public virtual ICollection<Playlist> PlaylistTargetUsers { get; set; } = new List<Playlist>();

    public virtual ICollection<PlaylistTrack> PlaylistTracks { get; set; } = new List<PlaylistTrack>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<TrackCountryExclusion> TrackCountryExclusions { get; set; } = new List<TrackCountryExclusion>();

    public virtual ICollection<TrackSource> TrackSources { get; set; } = new List<TrackSource>();

    public virtual ICollection<TrackTag> TrackTags { get; set; } = new List<TrackTag>();

    public virtual ICollection<Track> Tracks { get; set; } = new List<Track>();

    public virtual ICollection<UserAlbumLike> UserAlbumLikes { get; set; } = new List<UserAlbumLike>();

    public virtual ICollection<UserArtistFollow> UserArtistFollows { get; set; } = new List<UserArtistFollow>();

    public virtual ICollection<UserLibraryItemSetting> UserLibraryItemSettings { get; set; } = new List<UserLibraryItemSetting>();

    public virtual ICollection<UserTrackLike> UserTrackLikes { get; set; } = new List<UserTrackLike>();

    public virtual ICollection<UserTrackListen> UserTrackListens { get; set; } = new List<UserTrackListen>();

    internal static ReadOnlySpan<byte> FindFirstValue(object nameIdentifier)
    {
        throw new NotImplementedException();
    }
}
