using System;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.Helper;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.TrackServices;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace OnGaki_Server.Services.AlbumServices;

public interface IAlbumService
{
    Task<Result<AlbumModel>> GetAlbumAsync(
        Guid Id, 
        User user, 
        CancellationToken cancellationToken);
    
    Task<Result<List<AlbumTrackSlotModel>>> GetAlbumTracksAsync(
        Guid id,
        User user,
        CancellationToken cancellationToken
    );

    Task<Result<List<AlbumItemModel>>> SearchAlbumAsync(
        string SearchTerm, 
        User user, 
        CancellationToken cancellationToken);

    Task<Result<AlbumCoverResult>> GetCoverAsync(
        Guid albumId,
        int? size = null,
        CancellationToken cancellationToken = default
    );

    Task<Result<bool>> IsLikedAlbumAsync(
        Guid albumId,
        User user,
        CancellationToken cancellationToken = default
    );

    Task<Result<bool>> PutLikeAlbumAsync(
        Guid albumId,
        User user,
        CancellationToken cancellationToken = default
    );

    Task<Result<bool>> UnlikeAlbumAsync(
        Guid albumId,
        User user,
        CancellationToken cancellationToken = default
    );
}

public class AlbumService : IAlbumService
{
    private readonly OnGakiDbContext _db;
    private readonly AlbumAvailabilityService _albumAvailabilityService;
    private readonly TrackAvailabilityService _trackAvailabilityService;
    private readonly IWebHostEnvironment _env;
    private readonly UploadService _uploadService;

    public AlbumService (OnGakiDbContext db,
        AlbumAvailabilityService availabilityService,
        IWebHostEnvironment env,
        UploadService uploadService,
        TrackAvailabilityService trackAvailabilityService)
    {
        _db = db;
        _albumAvailabilityService = availabilityService;
        _env = env;
        _uploadService = uploadService;
        _trackAvailabilityService = trackAvailabilityService;
    }

    public async Task<Result<AlbumModel>> GetAlbumAsync(Guid Id, User user, CancellationToken cancellationToken = default)
    {
        var isAvailable = await _albumAvailabilityService.IsAvailableAsync(
            _db.Albums,
            Id,
            user.CountryCode,
            DateTime.UtcNow,
            includeUpcoming: true,
            cancellationToken
        );

        if (!isAvailable)
        {
            return Result<AlbumModel>
                .Failure(404, "Not found");
        }

        var album = await _db.Albums
            .AsNoTracking()
            .Select(a => new AlbumModel
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                AlbumType = a.AlbumType,
                Published = a.PublishedAt.HasValue ? a.PublishedAt.Value : DateTime.UtcNow,
                VisibleFrom = a.VisibleFrom,
                CoverPath = $"/api/albums/{a.Id}/cover",
                IsLiked = a.UserAlbumLikes.Any((x => x.UserId == user.Id)),
                IsUpcoming = a.VisibleFrom.HasValue && a.RealeseAt > DateTime.UtcNow,
                Desription = a.Decription,
                Artists = a.AlbumArtists
                    .OrderBy(artist => artist.Position)
                    .Select(artist => new AlbumArtistModel
                    {
                        Artist = new ArtistItemModel
                        {
                            Id = artist.Artist.Id,
                            Name = artist.Artist.Name,
                            Slug = artist.Artist.Slug,
                            AvatarPath = $"/api/artists/{artist.ArtistId}/avatar"
                        },
                        ArtistRole = artist.ArtistRole,
                        Position = artist.Position
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(a => a.Id == Id);

            if (album == null)
                return Result<AlbumModel>.Failure(404, "Album din't founded");
        
        return Result<AlbumModel>.Success(album);
    }

    public async Task<Result<List<AlbumTrackSlotModel>>> GetAlbumTracksAsync(Guid id, User user, CancellationToken cancellationToken = default)
    {
        var album = await _db.Albums.FirstOrDefaultAsync(a => a.Id == id);
        
        if (album == null)
            return Result<List<AlbumTrackSlotModel>>.Failure(404, "Album didn't found");

        var availableTracks = _trackAvailabilityService.Filter(
            _db.Tracks.AsNoTracking(),
            user.CountryCode
        );

        var query = _db.AlbumTrackSlots
            .AsNoTracking()
            .Where(slot => slot.AlbumId == id)
            // .Where(slot => slot.TrackId != null &&
            //     availableTracks.Any(track => track.Id == slot.TrackId))
            .OrderBy(slot => slot.DiscNumber)
            .ThenBy(slot => slot.TrackNumber);

        var tracks = await query
            .Select(slot => new AlbumTrackSlotModel
            {
                Track = new TrackItemModel
                {
#if DEBUG
                    Id = slot.Track == null ? Guid.Empty : slot.Track.Id,
                    Title = slot.Track == null ? (slot.PlaceholderTitle == null ? $"Track №{slot.TrackNumber}" : slot.PlaceholderTitle) : slot.Track.Title,
                    Slug = slot.Track == null ? "" : slot.Track.Slug,
                    DurationMs = slot.Track == null ? 0 : slot.Track.DurationMs ?? -1,
                    IsExlicit = slot.Track == null ? false : slot.Track.IsExlicit,
                    IsLiked = slot.Track == null ? false : slot.Track.UserTrackLikes.Any((x => x.UserId == user.Id)),
                    Artists = slot.Track == null ? new List<TrackArtists>() : slot.Track.TrackArtists
#else
                    Id = slot.Track.Id,
                    Title = slot.Track.Title,
                    Slug = slot.Track.Slug,
                    DurationMs = slot.Track.DurationMs ?? -1,
                    IsExlicit = slot.Track.IsExlicit,
                    IsLiked = slot.Track.UserTrackLikes.Any((x => x.UserId == user.Id)),
                    Artists = slot.Track.TrackArtists
#endif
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
                },
                IsAvailable = slot.Track != null && (slot.IsVisibleBeforeRelease == true ? slot.VisibleFrom < DateTime.UtcNow : slot.Track.Status == "published"),
                DiscNumber = slot.DiscNumber,
                TrackNumber = slot.TrackNumber
            })
            .ToListAsync(cancellationToken);

        return Result<List<AlbumTrackSlotModel>>.Success(tracks);
            
    }

    public async Task<Result<List<AlbumItemModel>>> SearchAlbumAsync(string SearchTerm, User user, CancellationToken cancellationToken = default)
    {
        var query = _db.Albums
            .AsNoTracking()
            .Where(a => 
                a.Title.ToLower().Contains(SearchTerm.ToLower())
                || a.Slug.ToLower().Contains(SearchTerm.ToLower()));

        var albums = await _albumAvailabilityService.Filter(
            query,
            user.CountryCode!,
            DateTime.UtcNow,
            includeUpcoming: true
        ).Select(a => new AlbumItemModel
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            AlbumType = a.AlbumType,
            CoverPath = $"/api/albums/{a.Id}/cover?size=320"
        })
        .ToListAsync(cancellationToken);

        if (albums == null)
            return Result<List<AlbumItemModel>>.Failure(404, "Albums din't founded");

        return Result<List<AlbumItemModel>>.Success(albums);
    }

    public async Task<Result<AlbumCoverResult>> GetCoverAsync(Guid albumId, int? size = null, CancellationToken cancellationToken = default)
    {
        if (size.HasValue && (size.Value < 1 || size.Value > 2048))
        {
            return Result<AlbumCoverResult>.Failure(
                400,
                "Size must be 1-2048 px."
            );
        }

        var album = await _db.Albums
            .AsNoTracking()
            .Where(a => a.Id == albumId)
            .Select(x => new {x.CoverPath})
            .FirstOrDefaultAsync(cancellationToken);

        if (album == null)
            return Result<AlbumCoverResult>
                .Failure(404,
                "Album wasn't found");

        if (string.IsNullOrWhiteSpace(album.CoverPath))
            return Result<AlbumCoverResult>
                .Failure(404,
                "The release haven't cover");

        var mediaRoot = _uploadService.MediaRoot;

        var albumDirectory = Path.GetFullPath(
            Path.Combine(mediaRoot, "uploads", "albums", albumId.ToString()))
            + Path.DirectorySeparatorChar;

        var relativePath = album.CoverPath
            .TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(mediaRoot, relativePath)
        );

        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        if (!fullPath.StartsWith(albumDirectory, comparison))
        {
            return Result<AlbumCoverResult>.Failure(
                404, "The cover didn't found"
            );
        }

        FileStream source;

        try
        {
            source = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 65536,
                options: FileOptions.Asynchronous | FileOptions.SequentialScan
            );
        }
        catch (FileNotFoundException)
        {
            return Result<AlbumCoverResult>.Failure(
                404, "File didn't found"
            );
        }
        catch (DirectoryNotFoundException)
        {
            return Result<AlbumCoverResult>.Failure(
                404, "File didn't found"
            );
        }

        if (!size.HasValue)
        {
            var provider = new FileExtensionContentTypeProvider();

            if (!provider.TryGetContentType(fullPath, out var contentType))
                contentType = "aplication/octet-stream";

            return Result<AlbumCoverResult>.Success(
                new AlbumCoverResult(source, contentType)
            );
        }

        await using var sourceToDispose = source;

        using var image = await Image.LoadAsync(
            source,
            cancellationToken
        );

        image.Mutate(context => context.AutoOrient());

        if (image.Width > size.Value || image.Height > size.Value)
        {
            image.Mutate(context => context.Resize(new ResizeOptions
            {
                Size = new Size(size.Value, size.Value),
                Mode = ResizeMode.Max
            }));
        }

        var output = new MemoryStream();

        try
        {
            await image.SaveAsWebpAsync(
                output,
                new WebpEncoder
                {
                    FileFormat = WebpFileFormatType.Lossy,
                    Quality = 80
                },
                cancellationToken
            );

            output.Position = 0;

            return Result<AlbumCoverResult>.Success(
                new AlbumCoverResult(output, "image/webp")
            );
        }
        catch
        {
            await output.DisposeAsync();
            throw;
        }
    }

    public async Task<Result<bool>> IsLikedAlbumAsync(Guid albumId, User user, CancellationToken cancellationToken = default)
    {
        
        var isAvailable = await _albumAvailabilityService.IsAvailableAsync(
            _db.Albums,
            albumId,
            user.CountryCode,
            DateTime.UtcNow,
            includeUpcoming: true,
            cancellationToken
        );

        if (!isAvailable)
        {
            return Result<bool>
                .Failure(404, "Not found");
        }

        var isAlbumLiked = await _db.UserAlbumLikes.AnyAsync(
            x => x.UserId == user.Id && x.AlbumId == albumId,
            cancellationToken
        );

        return Result<bool>.Success(isAlbumLiked);
    }

    public async Task<Result<bool>> PutLikeAlbumAsync(Guid albumId, User user, CancellationToken cancellationToken = default)
    {
        
        var isAvailable = await _albumAvailabilityService.IsAvailableAsync(
            _db.Albums,
            albumId,
            user.CountryCode,
            DateTime.UtcNow,
            includeUpcoming: true,
            cancellationToken
        );

        if (!isAvailable)
        {
            return Result<bool>
                .Failure(404, "Not found");
        }

        _db.UserAlbumLikes.Add(new UserAlbumLike
        {
            UserId = user.Id,
            AlbumId = albumId,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> UnlikeAlbumAsync(Guid albumId, User user, CancellationToken cancellationToken = default)
    {
        var isAvailable = await _albumAvailabilityService.IsAvailableAsync(
            _db.Albums,
            albumId,
            user.CountryCode,
            DateTime.UtcNow,
            includeUpcoming: true,
            cancellationToken
        );

        if (!isAvailable)
        {
            return Result<bool>
                .Failure(404, "Not found");
        }

        await _db.UserAlbumLikes
            .Where(x => x.UserId == user.Id && x.AlbumId == albumId)
            .ExecuteDeleteAsync(cancellationToken);

        return Result<bool>.Success(false);
    }
}
