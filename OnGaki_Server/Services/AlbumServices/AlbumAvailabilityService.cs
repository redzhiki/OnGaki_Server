using System;
using OnGaki_Server.ModelsDB;
using Microsoft.EntityFrameworkCore;

namespace OnGaki_Server.Services.AlbumServices;

public sealed class AlbumAvailabilityService
{
    public IQueryable<Album> Filter(
        IQueryable<Album> albums,
        string countryCode,
        DateTime utcNow,
        bool includeUpcoming = true
    )
    {
        if (string.IsNullOrWhiteSpace(countryCode))
        {
            throw new ArgumentException(
                "A region is required to check availability.",
                nameof(countryCode)
            );
        }
        var country = countryCode.Trim().ToUpperInvariant();

        return albums.Where(album =>
            album.Status == "published"

            && (
                album.RealeseAt.Value <= utcNow

                || (
                    includeUpcoming
                    && album.RealeseAt.Value > utcNow
                    && album.VisibleFrom.HasValue
                    && album.VisibleFrom.Value <= utcNow
                )
            )
            && !album.AlbumCountryExclusions.Any(
                exlusion => exlusion.CountryCode == country
            )
        );
    }

    public Task<bool> IsAvailableAsync(
        IQueryable<Album> albums,
        Guid albumId,
        string countryCode,
        DateTime utcNow,
        bool includeUpcoming = true,
        CancellationToken cancellationToken = default)
    {
        return Filter(albums, countryCode, utcNow, includeUpcoming)
            .AnyAsync(a => a.Id == albumId, cancellationToken);
    }
}
