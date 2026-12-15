using System;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.Helper;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;

namespace OnGaki_Server.Services.TrackServices;

public interface ITrackService
{
    public Task<Result<TrackModel>> GetTrackAsync(Guid id, User user, CancellationToken cancellationToken = default);
    public Task<Result<TrackFileResult>> GetTrackFileAsync(Guid id, User user, CancellationToken cancellationToken = default);
    public Task<Result<List<TrackItemModel>>> SearchTracksAsync(string searchTerm, User user, CancellationToken cancellationToken);
    public Task<Result<bool>> IsLikedTrackAsync(Guid id, User user, CancellationToken cancellationToken = default);
    public Task<Result<bool>> PutLikeTrackAsync(Guid id, User user, CancellationToken cancellationToken = default);
    public Task<Result<bool>> DeleteLikeTrackAsync(Guid id, User user, CancellationToken cancellationToken = default);
}

public class TrackService : ITrackService
{
    private readonly OnGakiDbContext _db;
    private readonly TrackAvailabilityService _availabilityService;
    private readonly UploadService _uploadService;

    public TrackService(OnGakiDbContext db, TrackAvailabilityService availabilityService, UploadService uploadService)
    {
        _db = db;
        _availabilityService = availabilityService;
        _uploadService = uploadService;
    }

    public async Task<Result<TrackModel>> GetTrackAsync(Guid id, User user, CancellationToken cancellationToken = default)
    {
        var isAvailable = await _availabilityService.IsAvailableAsync(
            _db.Tracks,
            id,
            user.CountryCode,
            cancellationToken
        );

        if (!isAvailable)
        {
            return Result<TrackModel>
                .Failure(404, "Not found");
        }

        var track = await _db.Tracks
            .AsNoTracking()
            .Select(t => new TrackModel
            {
                Id = t.Id,
                Title = t.Title,
                Slug = t.Slug,
                AudioPath = t.AudioPath,
                DuraionMs = t.DurationMs ?? 0,
                IsExlicit = t.IsExlicit,
                IsLiked = t.UserTrackLikes.Any((x => x.UserId == user.Id)),
                Artists = t.TrackArtists
                    .OrderBy(a => a.Position)
                    .Select(a => new TrackArtists
                    {
                        Artist = new ArtistItemModel
                        {
                            Id = a.Artist.Id,
                            Name = a.Artist.Name,
                            Slug = a.Artist.Slug,
                            AvatarPath = a.Artist.AvatarPath
                        },
                        ArtistRole = a.ArtistRole,
                        Position = a.Position
                    })
                    .ToList(),
                Album = t.AlbumTrackSlots.Where(a => a.TrackId == t.Id)
                    .OrderBy(a => a.Album.AlbumType)
                    .Select(a => new AlbumItemModel
                    {
                        Id = a.AlbumId,
                        Title = a.Album.Title,
                        Slug = a.Album.Slug,
                        AlbumType = a.Album.AlbumType,
                        CoverPath = a.Album.CoverPath ?? string.Empty
                    })
                    .FirstOrDefault() ?? new AlbumItemModel()
            })
            .FirstOrDefaultAsync(t => t.Id == id);
        
        if (track == null)
            return Result<TrackModel>
                .Failure(404, "Track not found");
        
        return Result<TrackModel>
            .Success(track);
    }

    public async Task<Result<TrackFileResult>> GetTrackFileAsync(Guid id, User user, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(user.CountryCode))
            return Result<TrackFileResult>.Failure(403, "A region is required to play this track.");

        var audioPath = await _availabilityService.Filter(_db.Tracks.AsNoTracking(), user.CountryCode)
            .Where(t => t.Id == id)
            .Select(t => t.AudioPath)
            .FirstOrDefaultAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(audioPath))
            return Result<TrackFileResult>.Failure(404, "Track not found. String is null");

        // AudioPath is a storage-relative path, never an arbitrary absolute filename.
        var relativePath = audioPath.TrimStart('/');
        if (!relativePath.StartsWith("uploads/tracks/", StringComparison.Ordinal)
            && !relativePath.StartsWith("App_Data/tracks/", StringComparison.Ordinal))
            return Result<TrackFileResult>.Failure(404, "Track audio not found. non absolute path");

        string fullPath;
        try
        {
            var category = relativePath.StartsWith("uploads/", StringComparison.Ordinal)
                ? "uploads" : "App_Data";
            var root = Path.GetFullPath(Path.Combine(_uploadService.MediaRoot, category, "tracks"))
                + Path.DirectorySeparatorChar;
            fullPath = Path.GetFullPath(Path.Combine(_uploadService.MediaRoot, relativePath));
            var comparison = OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (!fullPath.StartsWith(root, comparison))
                return Result<TrackFileResult>.Failure(404, "Track audio not found. Comparison");
        }
        catch (ArgumentException) { return Result<TrackFileResult>.Failure(404, "Track audio not found. ArgumentException"); }
        catch (NotSupportedException) { return Result<TrackFileResult>.Failure(404, $"Track audio not found. Not supported exception."); }
        catch (PathTooLongException) { return Result<TrackFileResult>.Failure(404, "Track audio not found. PathTooLongException"); }

        var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
        {
            ".mp3" => "audio/mpeg",
            ".flac" => "audio/flac",
            _ => null
        };
        if (contentType == null)
            return Result<TrackFileResult>.Failure(404, "Track audio not found. Type error");

        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            // The caller owns the stream. MVC closes it after sending the response.
            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read,
                FileShare.Read, bufferSize: 65536, options: FileOptions.Asynchronous);
            return Result<TrackFileResult>.Success(new TrackFileResult(stream, contentType));
        }
        catch (FileNotFoundException) { return Result<TrackFileResult>.Failure(404, "Track audio not found. FileNotFoundException"); }
        catch (DirectoryNotFoundException) { return Result<TrackFileResult>.Failure(404, "Track audio not found. DirectoryNotFoundException"); }
    }

    public async Task<Result<List<TrackItemModel>>> SearchTracksAsync(string searchTerm, User user, CancellationToken cancellationToken)
    {
        var query = _db.Tracks.Where(t => 
            t.Title.ToLower().Contains(searchTerm.ToLower())
            || t.Slug.ToLower().Contains(searchTerm.ToLower()));

        var tracks = await _availabilityService.Filter(query, user.CountryCode)
            .Select(t => new TrackItemModel
            {
                Id = t.Id,
                Title = t.Title,
                Slug = t.Slug,
                DurationMs = t.DurationMs ?? -1,
                IsExlicit = t.IsExlicit,
                IsLiked = t.UserTrackLikes.Any((x => x.UserId == user.Id)),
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
                        CoverPath = $"/api/albums/{slot.Album.Id}/cover"
                    })
                    .FirstOrDefault() ?? new AlbumItemModel()
            })
            .ToListAsync();
        
        return Result<List<TrackItemModel>>
            .Success(tracks);
    }

    public async Task<Result<bool>> IsLikedTrackAsync(Guid id, User user, CancellationToken cancellationToken = default)
    {
        var isAvailable = await _availabilityService.IsAvailableAsync(
            _db.Tracks,
            id,
            user.CountryCode,
            cancellationToken
        );

        if (!isAvailable)
        {
            return Result<bool>
                .Failure(404, "Not found");
        }

        var isLiked = await _db.UserTrackLikes
            .AnyAsync(ult => ult.UserId == user.Id && ult.TrackId == id, cancellationToken);
        
        return Result<bool>.Success(isLiked);
    }

    public async Task<Result<bool>> PutLikeTrackAsync(Guid id, User user, CancellationToken cancellationToken = default)
    {
        var isAvailable = await _availabilityService.IsAvailableAsync(
            _db.Tracks,
            id,
            user.CountryCode,
            cancellationToken
        );

        if (!isAvailable)
        {
            return Result<bool>
                .Failure(404, "Not found");
        }

        var like = new UserTrackLike
        {
            UserId = user.Id,
            TrackId = id
        };

        _db.UserTrackLikes.Add(like);
        await _db.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> DeleteLikeTrackAsync(Guid id, User user, CancellationToken cancellationToken = default)
    {
        var isAvailable = await _availabilityService.IsAvailableAsync(
            _db.Tracks,
            id,
            user.CountryCode,
            cancellationToken
        );

        if (!isAvailable)
        {
            return Result<bool>
                .Failure(404, "Not found");
        }

        var like = await _db.UserTrackLikes
            .FirstOrDefaultAsync(ult => ult.UserId == user.Id && ult.TrackId == id, cancellationToken);

        if (like == null)
        {
            return Result<bool>
                .Failure(404, "Not found");
        }

        _db.UserTrackLikes.Remove(like);
        await _db.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(false);
    }
}
