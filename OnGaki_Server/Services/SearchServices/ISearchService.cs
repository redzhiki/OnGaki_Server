using System;
using OnGaki_Server.Helper;
using OnGaki_Server.Models;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.AlbumServices;
using OnGaki_Server.Services.ArtistService;
using OnGaki_Server.Services.TrackServices;

namespace OnGaki_Server.Services.SearchServices;

public interface ISearchService
{
    Task<Result<List<SearchResultItem>>> SearchAsync(string query, User user, int limit = 20, CancellationToken cancellationToken = default);
}

public class SearchService : ISearchService
{
    private readonly IAlbumService _albumService;
    private readonly IArtistService _artistService;
    private readonly ITrackService _trackService;
    private readonly OnGakiDbContext _db;

    public SearchService(IAlbumService albumService, IArtistService artistService, ITrackService trackService, OnGakiDbContext db)
    {
        _albumService = albumService;
        _artistService = artistService;
        _trackService = trackService;
        _db = db;
    }

    public async Task<Result<List<SearchResultItem>>> SearchAsync(string query, User user, int limit = 20, CancellationToken cancellationToken = default)
    {
        var albums = await _albumService.SearchAlbumAsync(query, user, cancellationToken);
        var artists = await _artistService.SearchArtistAsync(query, user, cancellationToken);
        var tracks = await _trackService.SearchTracksAsync(query, user, cancellationToken);

        var results = new List<SearchResultItem>();

        if (tracks.IsSuccess)
        {
            results.AddRange(tracks.Value.Select(track => new SearchResultItem
            {
                Id = track.Id,
                Kind = "track",
                Title = track.Title,
                Slug = track.Slug,
                ImagePath = $"/api/albums/{track.Album.Id}/cover" ?? string.Empty,
                Creators = track.Artists.Select(artist => new CreatorsItemModel
                {
                    Id = artist.Artist.Id,
                    Kind = "artist",
                    Name = artist.Artist.Name,
                    Slug = artist.Artist.Slug,
                    Position = artist.Position
                })
                .OrderBy(c => c.Position)
                .ToList()
            }));
        }

        if (artists.IsSuccess)
        {
            results.AddRange(artists.Value.Select(artist => new SearchResultItem
            {
                Id = artist.Id,
                Kind = "artist",
                Title = artist.Name,
                Slug = artist.Slug,
                ImagePath = artist.AvatarPath
            }));
        }
        
        if (albums.IsSuccess)
        {
            results.AddRange(albums.Value.Select(album => new SearchResultItem
            {
                Id = album.Id,
                Kind = album.AlbumType,
                Title = album.Title,
                Slug = album.Slug,
                ImagePath = $"/api/albums/{album.Id}/cover",
                Creators = album.Artists.Select(artist => new CreatorsItemModel
                {
                    Id = artist.Artist.Id,
                    Kind = "artist",
                    Name = artist.Artist.Name,
                    Slug = artist.Artist.Slug,
                    Position = artist.Position
                })
                .OrderBy(c => c.Position)
                .ToList()
            }));
        }

        return Result<List<SearchResultItem>>.Success(results);
        
    }
}
