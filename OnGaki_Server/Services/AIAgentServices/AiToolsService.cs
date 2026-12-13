using System;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;

namespace OnGaki_Server.Services.AIAgentServices;

public class AiToolsService
{
    private readonly OnGakiDbContext _db;

    public AiToolsService(OnGakiDbContext db)
    {
        _db = db;
    }

    public sealed record SearchQuery(string searchTerm);

    [Description("Method for searching tracks by title")]
    public async Task<List<TrackItemModel>> SearchTrackByTitleAsync(
        [Description("Param for seaching")]
        string searchTerm,
        int limit = 5
    )
    {
        return await _db.Tracks.Where(t => t.Title.ToLower().Contains(searchTerm.ToLower())).Take(limit)
            .Select(t => new TrackItemModel
            {
                Id = t.Id,
                Title = t.Title,
                Slug = t.Slug,
                DurationMs = t.DurationMs ?? -1,
                IsExlicit = t.IsExlicit,
                //IsLiked = t.UserTrackLikes.Any((x => x.UserId == user.Id)),
                Artists = t.TrackArtists
                    .OrderBy(a => a.Position)
                    .Select(a => new TrackArtists
                    {
                        Artist = new ArtistItemModel
                        {
                            Id = a.ArtistId,
                            Name = a.Artist.Name,
                            Slug = a.Artist.Slug,
                            AvatarPath = a.Artist.AvatarPath
                        },
                        ArtistRole = a.ArtistRole,
                        Position = a.Position
                    })
                    .ToList(),
                Album = t.AlbumTrackSlots
                    .OrderBy(slot => slot.AlbumId)
                    .Select(slot => new AlbumItemModel
                    {
                        Id = slot.Album.Id,
                        Title = slot.Album.Title,
                        Slug = slot.Album.Slug,
                        AlbumType = slot.Album.AlbumType,
                        CoverPath = $"/api/albums/{slot.Album.Id}/cover?size=120"
                    })
                    .FirstOrDefault() ?? new AlbumItemModel()
            })
            .Take(limit)
            .ToListAsync();
    }

    [Description("Mehod for searching artists by name")]
    public async Task<List<ArtistItemModel>> SearchArtistByTitleAsync(
        [Description("Param for searching")]
        string searchTerm,
        int limit = 5
    )
    {
        return await _db.Artists
        .AsNoTracking()
        .Where(a => a.Name.ToLower().Contains(searchTerm.ToLower()))
        .Select(a => new ArtistItemModel
        {
            Id = a.Id,
            Name = a.Name,
            Slug = a.Slug,
            AvatarPath = a.AvatarPath == null ? null : $"/api/artists/{a.Id}/avatar",
            //IsFollowed = a.UserArtistFollows.Any((x => x.UserId == user.Id))
        })
        .Take(limit)
        .ToListAsync();
    }

    [Description("Method for retrieving a list of an artist's songs")]
    public async Task<List<TrackItemModel>> GetArtistTracksAsync(
        [Description("Artist id")]
        Guid artistId,
        int limit = 5
    )
    {
        return await _db.TrackArtists.Where(ta => ta.ArtistId == artistId).Select(ta => ta.Track).Take(limit)
            .Select(t => new TrackItemModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    Slug = t.Slug,
                    DurationMs = t.DurationMs ?? -1,
                    IsExlicit = t.IsExlicit,
                    //IsLiked = t.UserTrackLikes.Any((x => x.UserId == user.Id)),
                    Artists = t.TrackArtists
                        .OrderBy(a => a.Position)
                        .Select(a => new TrackArtists
                        {
                            Artist = new ArtistItemModel
                            {
                                Id = a.ArtistId,
                                Name = a.Artist.Name,
                                Slug = a.Artist.Slug,
                                AvatarPath = a.Artist.AvatarPath
                            },
                            ArtistRole = a.ArtistRole,
                            Position = a.Position
                        })
                        .ToList(),
                    Album = t.AlbumTrackSlots
                        .OrderBy(slot => slot.AlbumId)
                        .Select(slot => new AlbumItemModel
                        {
                            Id = slot.Album.Id,
                            Title = slot.Album.Title,
                            Slug = slot.Album.Slug,
                            AlbumType = slot.Album.AlbumType,
                            CoverPath = $"/api/albums/{slot.Album.Id}/cover?size=120"
                        })
                        .FirstOrDefault() ?? new AlbumItemModel()
                })
                .Take(limit)
                .ToListAsync();
    }

    [Description("Method for searching albums")]
    public async Task<List<AlbumItemModel>> SearchAlbumByNameAsync(
        [Description("Param for searching")]
        string searchTerm,
        int limit = 5
    )
    {
        return await _db.Albums.Where(a => a.Title.ToLower().Contains(searchTerm.ToLower()))
            .AsNoTracking()
            .Select(a => new AlbumItemModel
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                AlbumType = a.AlbumType,
                CoverPath = $"/api/albums/{a.Id}/cover?size=320"
            })
            .Take(limit)
            .ToListAsync();
    }

    [Description("Method for getting album tracks by album id")]
    public async Task<List<TrackItemModel>> AlbumTracksByIdAsync(
        [Description("Album id")]
        Guid albumId,
        int limit = 5
    )
    {
        return await _db.AlbumTrackSlots.Where(slot => slot.AlbumId == albumId
            && slot.Album.Status == "published")
            .Select(slot => new TrackItemModel
                {
//#if DEBUG
                    Id = slot.Track == null ? Guid.Empty : slot.Track.Id,
                    Title = slot.Track == null ? (slot.PlaceholderTitle == null ? $"Track №{slot.TrackNumber}" : slot.PlaceholderTitle) : slot.Track.Title,
                    Slug = slot.Track == null ? "" : slot.Track.Slug,
                    DurationMs = slot.Track == null ? 0 : slot.Track.DurationMs ?? -1,
                    IsExlicit = slot.Track == null ? false : slot.Track.IsExlicit,
                    //IsLiked = slot.Track == null ? false : slot.Track.UserTrackLikes.Any((x => x.UserId == user.Id)),
                    Artists = slot.Track == null ? new List<TrackArtists>() : slot.Track.TrackArtists
// #else
//                     Id = slot.Track.Id,
//                     Title = slot.Track.Title,
//                     Slug = slot.Track.Slug,
//                     DurationMs = slot.Track.DurationMs ?? -1,
//                     IsExlicit = slot.Track.IsExlicit,
//                     IsLiked = slot.Track.UserTrackLikes.Any((x => x.UserId == user.Id)),
//                     Artists = slot.Track.TrackArtists
// #endif
                        .Select(art => new TrackArtists
                        {
                            Artist = new ArtistItemModel
                            {
                                Id = art.ArtistId,
                                Name = art.Artist.Name,
                                Slug = art.Artist.Slug,
                                AvatarPath = art.Artist.AvatarPath
                            }
                        })
                        .ToList(),
                    Album = new AlbumItemModel
                    {
                        Id = slot.Album.Id,
                        Title = slot.Album.Title,
                        Slug = slot.Album.Slug,
                        AlbumType = slot.Album.AlbumType,
                        CoverPath = slot.Album.CoverPath ?? string.Empty
                    }
                })
                .Take(limit)
                .ToListAsync();
    }
}
