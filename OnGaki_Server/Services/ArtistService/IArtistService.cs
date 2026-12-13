using System;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.Helper;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.AlbumServices;
using OnGaki_Server.Services.TrackServices;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace OnGaki_Server.Services.ArtistService;

public interface IArtistService
{
    Task<Result<ArtistModel>> GetArtistAsync(
        Guid Id,
        User user,
        CancellationToken cancellationToken);
    Task<Result<List<ArtistItemModel>>> SearchArtistAsync(
        string searchTerm, 
        User user,
        CancellationToken cancellationToken);
    Task<Result<List<ArtistTrackItemModel>>> GetArtistTracksAsync(
        Guid Id,
        User user,
        CancellationToken cancellationToken);
    Task<Result<List<AlbumItemModel>>> GetArtistAlbumsAsync(
        Guid Id,
        User user,
        CancellationToken cancellationToken);
    Task<Result<AlbumCoverResult>> GetAvatarAsync(
        Guid artistId, 
        int? size = null, 
        CancellationToken cancellationToken = default);
    Task<Result<AlbumCoverResult>> GetHeaderAsync(
        Guid artistId,
        int? size = null,
        CancellationToken cancellationToken = default
    );
    Task<Result<bool>> IsFollowedArtistAsync(
        Guid artistId,
        User user,
        CancellationToken cancellationToken = default
    );
    Task<Result<bool>> AddFollowArtistAsync(
        Guid artistId,
        User user,
        CancellationToken cancellationToken = default
    );
    Task<Result<bool>> DeleteFollowArtistAsync(
        Guid artistId,
        User user,
        CancellationToken cancellationToken = default
    );
}

public class ArtistService : IArtistService
{
    private readonly OnGakiDbContext _db;
    private readonly TrackAvailabilityService _trackAvailability;
    private readonly AlbumAvailabilityService _albumAvailability;
    private readonly UploadService _uploadService;

    public ArtistService(OnGakiDbContext db, 
        TrackAvailabilityService trackAvailabilityService,
        AlbumAvailabilityService albumAvailabilityService,
        UploadService uploadService)
    {
        _db = db;
        _trackAvailability = trackAvailabilityService;
        _albumAvailability = albumAvailabilityService;
        _uploadService = uploadService;
    }

    public async Task<Result<ArtistModel>> GetArtistAsync(Guid Id, User user, CancellationToken cancellationToken)
    {
        var artist = await _db.Artists
            .AsNoTracking()
            .Select(a => new ArtistModel
            {
                Id = a.Id,
                Name = a.Name,
                Slug = a.Slug,
                Description = a.Description,
                AvatarPath = a.AvatarPath == null ? string.Empty : $"/api/artists/{a.Id}/avatar",
                HeaderPath = a.HeaderPath == null ? string.Empty : $"/api/artists/{a.Id}/header",
                IsFollowed = a.UserArtistFollows.Any((x => x.UserId == user.Id)),
                VerificationStatus = a.VerificationStatus,
                ListenersPerMonthCount = a.TrackArtists
                    .SelectMany(ta => ta.Track.UserTrackListens)
                    .Where(utp => utp.StartedAt >= DateTime.UtcNow.AddMonths(-1) 
                        && utp.ListenedMs >= 30000
                        && utp.RoyaltyEligible == true)
                    .Count(),
                FollowersCount = a.UserArtistFollows
                    .Where(af => af.Artist == a)
                    .Count()
                    
            })
            .FirstOrDefaultAsync(a => a.Id == Id);

        if (artist == null)
            return Result<ArtistModel>.Failure(404, "Artist didn't found");

        switch (artist.VerificationStatus)
        {
            case "verified": artist.VerificationStatus="verified"; break;
            default: artist.VerificationStatus="unverified"; break;
        }
        return Result<ArtistModel>.Success(artist);

    }
    
    public async Task<Result<List<ArtistTrackItemModel>>> GetArtistTracksAsync(Guid Id, User user, CancellationToken cancellationToken)
    {
        var query = _db.Tracks
            .AsNoTracking()
            .Where(track => track.TrackArtists.Any(a => a.Artist.Id == Id));

        var tracks = await _trackAvailability.Filter(query, user.CountryCode)
            .Select(track => new ArtistTrackItemModel
            {
                Track = (new TrackItemModel
                {
                    Id = track.Id,
                    Title = track.Title,
                    Slug = track.Slug,
                    DurationMs = track.DurationMs ?? -1,
                    IsExlicit = track.IsExlicit,
                    IsLiked = track.UserTrackLikes.Any((x => x.UserId == user.Id)),
                    Artists = track.TrackArtists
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
                    Album = track.AlbumTrackSlots
                        .OrderBy(a => a.Album.AlbumType)
                        .Select(slot => new AlbumItemModel
                        {
                            Id = slot.Album.Id,
                            Title = slot.Album.Title,
                            Slug = slot.Album.Slug,
                            AlbumType = slot.Album.AlbumType,
                            CoverPath = $"/api/albums/{slot.Album.Id}/cover"
                        })
                        .FirstOrDefault() ?? new AlbumItemModel()
                }),
                ListingCount = track.UserTrackListens.Where(utl => utl.RoyaltyEligible == true).Count()
            })
            .OrderByDescending(t => t.ListingCount)
            .Take(10)
            .ToListAsync();

        if (tracks == null)
            return Result<List<ArtistTrackItemModel>>
                .Failure(404, "Tracks artists didn't found");
        
        return Result<List<ArtistTrackItemModel>>.Success(tracks);
    }

    public async Task<Result<List<AlbumItemModel>>> GetArtistAlbumsAsync(Guid Id, User user, CancellationToken cancellationToken)
    {
        var query = _db.Albums.Where(a => a.AlbumArtists.Any(art => art.ArtistId == Id));

        var albums = await _albumAvailability.Filter(query, 
            user.CountryCode,
            DateTime.UtcNow, 
            true)
            .OrderByDescending(a => a.RealeseAt)
            .Select(a => new AlbumItemModel
            {
                Id = a.Id,
                Title = a.Title,
                Slug = a.Slug,
                AlbumType = a.AlbumType,
                CoverPath = a.CoverPath ?? string.Empty
            })
            .ToListAsync();

        if (albums == null)
            return Result<List<AlbumItemModel>>
                .Failure(404, "Releases didn't found");

        return Result<List<AlbumItemModel>>
            .Success(albums);
    }

    public async Task<Result<List<ArtistItemModel>>> SearchArtistAsync(string searchTerm, User user, CancellationToken cancellationToken)
    {
        var artists = await _db.Artists
        .AsNoTracking()
        .Where(a => a.Name.ToLower().Contains(searchTerm.ToLower()))
        .Select(a => new ArtistItemModel
        {
            Id = a.Id,
            Name = a.Name,
            Slug = a.Slug,
            AvatarPath = a.AvatarPath == null ? null : $"/api/artists/{a.Id}/avatar",
            IsFollowed = a.UserArtistFollows.Any((x => x.UserId == user.Id))
        })
        .ToListAsync();

        if (artists == null)
            return Result<List<ArtistItemModel>>
                .Failure(404, "Artists didn't found");

        return Result<List<ArtistItemModel>>
            .Success(artists);    
    }

    public async Task<Result<AlbumCoverResult>> GetAvatarAsync(Guid artistId, int? size = null, CancellationToken cancellationToken = default)
    {
        if (size.HasValue && (size.Value < 1 || size.Value > 2048))
        {
            return Result<AlbumCoverResult>.Failure(
                400,
                "Size must be 1-2048 px."
            );
        }

        var artist = await _db.Artists
            .AsNoTracking()
            .Where(a => a.Id == artistId)
            .Select(x => new {x.AvatarPath})
            .FirstOrDefaultAsync(cancellationToken);

        if (artist == null)
            return Result<AlbumCoverResult>
                .Failure(404,
                "Album wasn't found");

        if (string.IsNullOrWhiteSpace(artist.AvatarPath))
            return Result<AlbumCoverResult>
                .Failure(404,
                "The release haven't cover");

        var mediaRoot = _uploadService.MediaRoot;

        var artistDirectory = Path.GetFullPath(
            Path.Combine(mediaRoot, "uploads", "artists", artistId.ToString()))
            + Path.DirectorySeparatorChar;

        var relativePath = artist.AvatarPath
            .TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(mediaRoot, relativePath)
        );

        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        if (!fullPath.StartsWith(artistDirectory, comparison))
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

    public async Task<Result<AlbumCoverResult>> GetHeaderAsync(Guid artistId, int? size = null, CancellationToken cancellationToken = default)
    {
        if (size.HasValue && (size.Value < 1 || size.Value > 2048))
        {
            return Result<AlbumCoverResult>.Failure(
                400,
                "Size must be 1-2048 px."
            );
        }

        var artist = await _db.Artists
            .AsNoTracking()
            .Where(a => a.Id == artistId)
            .Select(x => new {x.HeaderPath})
            .FirstOrDefaultAsync(cancellationToken);

        if (artist == null)
            return Result<AlbumCoverResult>
                .Failure(404,
                "Album wasn't found");

        if (string.IsNullOrWhiteSpace(artist.HeaderPath))
            return Result<AlbumCoverResult>
                .Failure(404,
                "The release haven't cover");

        var mediaRoot = _uploadService.MediaRoot;

        var artistDirectory = Path.GetFullPath(
            Path.Combine(mediaRoot, "uploads", "artists", artistId.ToString()))
            + Path.DirectorySeparatorChar;

        var relativePath = artist.HeaderPath
            .TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        var fullPath = Path.GetFullPath(
            Path.Combine(mediaRoot, relativePath)
        );

        var comparison = OperatingSystem.IsWindows()
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        if (!fullPath.StartsWith(artistDirectory, comparison))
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

    public async Task<Result<bool>> IsFollowedArtistAsync(Guid artistId, User user, CancellationToken cancellationToken = default)
    {
        var isFollowing = await _db.UserArtistFollows.AnyAsync(cancellationToken);

        return Result<bool>.Success(isFollowing);
    }

    public async Task<Result<bool>> AddFollowArtistAsync(Guid artistId, User user, CancellationToken cancellationToken = default)
    {
        _db.UserArtistFollows.Add(new UserArtistFollow
        {
            UserId = user.Id,
            ArtistId = artistId,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteFollowArtistAsync(Guid artistId, User user, CancellationToken cancellationToken = default)
    {
        await _db.UserArtistFollows
            .Where(x => x.UserId == user.Id && x.ArtistId == artistId)
            .ExecuteDeleteAsync(cancellationToken);

        return Result<bool>.Success(false);
    }
}
