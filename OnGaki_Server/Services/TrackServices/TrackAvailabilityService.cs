using System;
using System.Collections.Immutable;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.ModelsDB;

namespace OnGaki_Server.Services.TrackServices;

public sealed class TrackAvailabilityService
{
    public IQueryable<Track> Filter(
        IQueryable<Track> tracks,
        string countryCode
    )
    {
        if (string.IsNullOrEmpty(countryCode))
        throw new ArgumentException(
            "A region is required to check availability.",
            nameof(countryCode)
        );

        var country = countryCode.Trim().ToUpperInvariant();

        return tracks.Where(track =>

            track.Status == "published"

            &&

            track.AlbumTrackSlots.Any(ats => ats.Track == track) == false ? false : track.AlbumTrackSlots.Where(ats => ats.Track == track)
                .FirstOrDefault().Album.RealeseAt <= DateTime.UtcNow

            &&

            !track.TrackCountryExclusions.Any(
                exlucion => exlucion.CountryCode == country
            )
        );
    }

    public Task<bool> IsAvailableAsync(
        IQueryable<Track> tracks,
        Guid trackId,
        string countryCode,
        CancellationToken cancellationToken = default
    )
    {
        return Filter(tracks, countryCode)
            .AnyAsync(a => a.Id == trackId, cancellationToken);
    }
}
