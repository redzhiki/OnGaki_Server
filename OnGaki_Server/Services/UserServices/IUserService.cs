using System;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.Helper;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.AlbumServices;
using OnGaki_Server.Services.TrackServices;

namespace OnGaki_Server.Services.UserServices;

public interface IUserService
{
    Task<Result<List<LibraryItemModel>>> GetUserLibraryAsync(User user, CancellationToken cancellationToken);
    Task<Result<List<TrackItemPlaylistModel>>> GetUserLikedTracks(User user, CancellationToken cancellationToken);
    Task<Result<List<TrackItemPlaylistModel>>> GetUserRecentListenTracks(User user, CancellationToken cancellationToken);
    
}

public class UserService : IUserService
{
    private readonly OnGakiDbContext _db;
    private readonly AlbumAvailabilityService _albumAvailabilityService;
    private readonly TrackAvailabilityService _trackAvailabilityService;

    public UserService(OnGakiDbContext db,
        AlbumAvailabilityService albumAvailabilityService,
        TrackAvailabilityService trackAvailabilityService)
    {
        _db = db;
        _albumAvailabilityService = albumAvailabilityService;
        _trackAvailabilityService = trackAvailabilityService;
    }

    public async Task<Result<List<LibraryItemModel>>> GetUserLibraryAsync(
    User user,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(user.CountryCode))
        {
            return Result<List<LibraryItemModel>>.Failure(
                400,
                "Не указана страна пользователя.");
        }

        // Доступные релизы. Пока только строим запрос.
        var availableAlbums = _albumAvailabilityService.Filter(
            _db.Albums.AsNoTracking(),
            user.CountryCode,
            DateTime.UtcNow,
            includeUpcoming: true);

        // Настройки только релизов текущего пользователя.
        var albumSettings = _db.UserLibraryItemSettings
            .AsNoTracking()
            .Where(x =>
                x.UserId == user.Id &&
                (x.ItemType == "album" || 
                    x.ItemType == "single" || 
                    x.ItemType == "compilation"));

        var albums = _db.UserAlbumLikes
            .AsNoTracking()
            .Where(x => x.UserId == user.Id)

            // Соединяем лайки с доступными релизами.
            // Сохраняем и релиз, и дату лайка.
            .Join(
                availableAlbums,
                like => like.AlbumId,
                album => album.Id,
                (like, album) => new
                {
                    Album = album,
                    AddedAt = like.CreatedAt
                })

            // Присоединяем настройки.
            .GroupJoin(
                albumSettings,
                item => item.Album.Id,
                settings => settings.ItemId,
                (item, settings) => new
                {
                    item.Album,
                    item.AddedAt,
                    Settings = settings
                })

            // Оставляем релиз в результате даже без настроек.
            .SelectMany(
                x => x.Settings.DefaultIfEmpty(),
                (x, settings) => new LibraryItemModel
                {
                    ItemType = x.Album.AlbumType,
                    ItemId = x.Album.Id,
                    Title = x.Album.Title,
                    AddedAt = x.AddedAt,
                    ImageUrl = x.Album.CoverPath,

                    IsPinned = settings == null
                        ? false
                        : settings.IsPinned,

                    Position = settings == null
                        ? (int?)null
                        : settings.Position,

                    LastOpenedAt = settings == null
                        ? (DateTime?)null
                        : settings.LastOpenedAt
                });

            var qeuryArtists = _db.Artists
                .AsNoTracking();

            var artistSettings = _db.UserLibraryItemSettings
                .AsNoTracking()
                .Where(x => x.UserId == user.Id
                    && x.ItemType == "track");
            
            var artists = _db.UserArtistFollows
                .AsNoTracking()
                .Where(x => x.UserId == user.Id)
                .Join(
                    qeuryArtists,
                    like => like.ArtistId,
                    artist => artist.Id,
                    (like, artist) => new
                    {
                        Artist = artist,
                        AddedAt = like.CreatedAt
                    })
                .GroupJoin(
                    artistSettings,
                    item => item.Artist.Id,
                    settings => settings.ItemId,
                    (item, settings) => new
                    {
                        item.Artist,
                        item.AddedAt,
                        Settings = settings
                    }
                )
                .SelectMany(
                    x => x.Settings.DefaultIfEmpty(),
                    (x, settings) => new LibraryItemModel
                    {
                        ItemType = "artist",
                        ItemId = x.Artist.Id,
                        Title = x.Artist.Name,
                        AddedAt = x.AddedAt,
                        ImageUrl = x.Artist.AvatarPath,

                        IsPinned = settings == null
                            ? false
                            : settings.IsPinned,

                        Position = settings == null
                            ? (int?)null
                            : settings.Position,

                        LastOpenedAt = settings == null
                            ? (DateTime?)null
                            : settings.LastOpenedAt
                    }
                );
        var library = albums.Concat(artists);

        var items = await library
            .OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.AddedAt)
            .ThenBy(x => x.ItemType)
            .ThenBy(x => x.ItemId)
            .ToListAsync(cancellationToken);

        items.Insert(0, new LibraryItemModel
        {
            ItemType = "liked_tracks",
            ItemId = Guid.Empty, // у системного плейлиста нет записи в БД
            Title = "Liked tracks",
            AddedAt = DateTime.UnixEpoch,
            ImageUrl = "/images/liked_song_image.png",
            IsPinned = true
        });

        items.Insert(1, new LibraryItemModel
        {
            ItemType = "recent_listen",
            ItemId = Guid.Empty,
            Title = "Recent listen tracks",
            AddedAt = DateTime.UnixEpoch,
            ImageUrl = "/images/playback_history.png",
            IsPinned = true
        });

        return Result<List<LibraryItemModel>>.Success(items);
    }

    public async Task<Result<List<TrackItemPlaylistModel>>> GetUserLikedTracks(User user, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(user.CountryCode))
        {
            return Result<List<TrackItemPlaylistModel>>.Failure(
                400,
                "Не указана страна пользователя.");
        }

        var availableTracks = _trackAvailabilityService.Filter(_db.Tracks, user.CountryCode);

        var tracks = await _db.UserTrackLikes.Where(u => u.UserId == user.Id)
            .AsNoTracking()
            .Join(
                availableTracks,
                like => like.TrackId,
                track => track.Id,
                (like, track) => new
                {
                    Track = track,
                    AddedAt = like.CreatedAt
                })
                .OrderByDescending(x => x.AddedAt)
                .ThenBy(x => x.Track.Id)
                .Select(x => new TrackItemPlaylistModel
                {
                    AddedAt = x.AddedAt,
                    Track = new TrackItemModel
                    {
                        Id = x.Track.Id,
                        Title = x.Track.Title,
                        Slug = x.Track.Slug,
                        DurationMs = x.Track.DurationMs ?? -1,
                        IsExlicit = x.Track.IsExlicit,
                        IsLiked = true,
                        Artists = x.Track.TrackArtists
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
                        Album = x.Track.AlbumTrackSlots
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
                    }
                })
                .ToListAsync(cancellationToken);
        for (var i = 0; i < tracks.Count; i++)
        {
            tracks[i].Position = i + 1;
        }

        return Result<List<TrackItemPlaylistModel>>.Success(tracks);
    }

    public async Task<Result<List<TrackItemPlaylistModel>>> GetUserRecentListenTracks(User user, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(user.CountryCode))
        {
            return Result<List<TrackItemPlaylistModel>>.Failure(
                400,
                "Не указана страна пользователя.");
        }

        var availableTracks = _trackAvailabilityService.Filter(_db.Tracks, user.CountryCode);

        var tracks = await _db.UserTrackListens.Where(t => t.UserId == user.Id && t.ListenedMs >= 30000)
            .AsNoTracking()
            .Join(availableTracks,
                history => history.TrackId,
                track => track.Id,
                (history, track) => new
                {
                    Track = track,
                    StartedAt = history.StartedAt
                })
                .OrderByDescending(x => x.StartedAt)
                .Select(x => new TrackItemPlaylistModel
                {
                    AddedAt = x.StartedAt,
                    Track = new TrackItemModel
                    {
                        Id = x.Track.Id,
                        Title = x.Track.Title,
                        Slug = x.Track.Slug,
                        DurationMs = x.Track.DurationMs ?? -1,
                        IsExlicit = x.Track.IsExlicit,
                        IsLiked = true,
                        Artists = x.Track.TrackArtists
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
                        Album = x.Track.AlbumTrackSlots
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
                    }
                })
                .ToListAsync(cancellationToken);

        for (var i = 0; i < tracks.Count; i++)
        {
            tracks[i].Position = i + 1;
        }

        return Result<List<TrackItemPlaylistModel>>.Success(tracks);
    }
}
